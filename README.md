# CardVault 🃏

CardVault is een **transactionele chatbot in Microsoft Teams** voor een trading card winkel die enkel Pokémon-kaarten verkoopt. Klanten stellen vragen in gewone taal, bijvoorbeeld *"Heb je nog een Charizard uit Obsidian Flames in near mint?"*, en kunnen die kaart meteen reserveren om in de winkel af te halen.

De bot praat niet alleen. Hij voert ook echte acties uit op onze eigen .NET-API.

> Project voor **Challenge 2** door **Arne Van Gorp** en **Wesley Steijvers Wolfs**.

---

## Inhoud

- [Functionaliteit](#functionaliteit)
- [Architectuur](#architectuur)
- [Projectstructuur](#projectstructuur)
- [Database](#database)
- [Tool-functies](#tool-functies)
- [API-endpoints](#api-endpoints)
- [Adaptive cards](#adaptive-cards)
- [Externe API: TCGdex](#externe-api-tcgdex)
- [Aan de slag](#aan-de-slag)
- [Checklist requirements](#checklist-requirements)
- [Team](#team)

---

## Functionaliteit

Via de bot kan een klant:

- 🔍 **kaarten zoeken** op naam, set, zeldzaamheid of conditie, met de echte kaartafbeelding erbij;
- 📄 **details bekijken**: prijs, voorraad, conditie en zeldzaamheid van een kaart;
- 👤 **zich registreren** als klant;
- 🛒 **een of meer kaarten reserveren** met een gekozen ophaaldatum;
- 📋 **zijn reservaties opvragen**, de ophaaldatum of het aantal **wijzigen**, of een reservatie **annuleren**.

**Waarom een chatbot?** Verzamelaars zoeken vaak heel specifiek (set, kaartnummer, conditie). In een gesprek gaat dat sneller dan via filters, en de bot combineert voorraad, prijs en reservatie in één flow.

---

## Architectuur

```mermaid
flowchart LR
    Teams[Microsoft Teams] --> AzureBot[Azure Bot<br/>EchoBot op Azure]
    AzureBot --> Ngrok[ngrok-tunnel]
    Ngrok --> BotAPI[Bot.API<br/>lokaal]
    BotAPI --> BotCore[Bot.Core<br/>OpenAI-agent + tools]
    BotCore <--> OpenAI[OpenAI]
    BotCore --> API[CardVault API<br/>lokaal]
    API --> DB[(SQL Server)]
    API --> TCGdex[TCGdex API<br/>kaartafbeeldingen]
    BotCore -.-> Blob[Azure Blob Storage<br/>logo, iconen, banners]
```

1. Een bericht in Teams gaat via de **Azure Bot** en de **ngrok-tunnel** naar **Bot.API**.
2. **Bot.Core** laat **OpenAI** kiezen welke tool nodig is.
3. De tool roept een endpoint van de **CardVault API** aan.
4. De API leest of schrijft in de **database** en haalt kaartafbeeldingen op via **TCGdex**.
5. De bot antwoordt met een **adaptive card**.

---

## Projectstructuur

We volgen de projectstructuur uit de lessen: **drie solutions**, waarvan enkel de AzureBot op Azure draait.

| Solution | Projecten | Draait op | Verantwoordelijkheid |
|---|---|---|---|
| **AzureBot** | EchoBot | Azure | Bot-registratie met het Teams-kanaal geactiveerd |
| **Bot** | Bot.API, Bot.Core | Lokaal (via ngrok) | Bot.API ontvangt de berichten. Bot.Core bevat de OpenAI-agent, de tool-definities en de adaptive card-templates |
| **API** | API, Core, DAL | Lokaal | De CardVault-API, in lagen opgebouwd |

### Lagen van de API

| Laag | Inhoud |
|---|---|
| **API** | Controllers en DTO's |
| **Core** | Services, businessregels (o.a. voorraadcontrole), `ITcgDexService` voor de afbeeldingen |
| **DAL** | `DbContext`, generieke en specifieke repositories (repository pattern) |

Alle calls zijn **asynchroon** (`async`/`await`).

> Lukt het niet om de AzureBot met onze eigen subscription te hosten, dan gebruiken we de AzureBot van de docent.

---

## Database

**Entity Framework Core (code first)** met **SQL Server**. Er zijn vier tabellen met drie één-op-veelrelaties, en de bot gebruikt ze alle vier.

```mermaid
erDiagram
    Klant ||--o{ Reservatie : "maakt"
    Reservatie ||--o{ ReservatieLijn : "bevat"
    Kaart ||--o{ ReservatieLijn : "staat in"

    Klant {
        int Id PK
        string Voornaam
        string Achternaam
        string Email
        string Telefoon
        datetime AangemaaktOp
    }
    Kaart {
        int Id PK
        string ExternKaartId
        string Naam
        string SetNaam
        string Zeldzaamheid
        string Conditie
        decimal Prijs
        int Voorraad
        bool IsTeKoop
    }
    Reservatie {
        int Id PK
        int KlantId FK
        date Ophaaldatum
        string Status
        string Ophaalcode
        string Opmerking
        datetime AangemaaktOp
    }
    ReservatieLijn {
        int Id PK
        int ReservatieId FK
        int KaartId FK
        int Aantal
        decimal PrijsBijReservatie
    }
```

**Belangrijke regels**

- `Kaart` bevat enkel wat de winkel zelf beheert: naam, set, zeldzaamheid, conditie, prijs en voorraad. Die gegevens voeren we zelf in via **seed data**.
- Alleen de **afbeelding** komt uit de externe API, via `ExternKaartId`.
- Bij een reservatie wordt de prijs bewaard in `PrijsBijReservatie`. Zo verandert een latere prijswijziging bestaande reservaties niet.
- `Reservatie.Status` kan zijn: `Open`, `Klaar`, `Afgehaald` of `Geannuleerd`.

---

## Tool-functies

De bot heeft **negen OpenAI tool-functies**. Elke functie roept een endpoint van onze API aan: vijf lezen data, twee voegen data toe en twee wijzigen data.

| # | Tool-functie | Soort | Wat het doet |
|---|---|---|---|
| 1 | `ZoekKaarten` | lezen | Zoekt kaarten in voorraad, met afbeelding uit de externe API |
| 2 | `GetKaartDetails` | lezen | Toont alle info van één kaart, ook conditie, prijs en voorraad |
| 3 | `GetSets` | lezen | Toont welke sets de winkel in voorraad heeft, met het aantal kaarten per set |
| 4 | `GetKlant` | lezen | Zoekt een bestaande klant op e-mailadres |
| 5 | `GetMijnReservaties` | lezen | Geeft de reservaties met hun lijnen en status |
| 6 | `RegistreerKlant` | toevoegen | Maakt een klant aan (voornaam, achternaam, e-mail, telefoon, eventueel opmerking) |
| 7 | `MaakReservatie` | toevoegen | Maakt een reservatie, neemt de prijs van de kaart over en verlaagt de voorraad |
| 8 | `WijzigReservatie` | wijzigen | Past ophaaldatum, aantal of opmerking aan |
| 9 | `AnnuleerReservatie` | wijzigen | Zet de status op `Geannuleerd` en zet de voorraad terug |

`MaakReservatie` heeft vijf invoervelden: `KlantId`, `KaartId`, `Aantal`, `Ophaaldatum` en `Opmerking`. Daarnaast worden `PrijsBijReservatie` en een unieke `Ophaalcode` automatisch ingevuld.

---

## API-endpoints

| Methode | Endpoint | Gebruikt door |
|---|---|---|
| `GET` | `/api/kaarten?naam=&set=&conditie=` | `ZoekKaarten` |
| `GET` | `/api/kaarten/{id}` | `GetKaartDetails` |
| `GET` | `/api/kaarten/sets` | `GetSets` |
| `GET` | `/api/klanten?email=` | `GetKlant` |
| `GET` | `/api/klanten/{id}/reservaties` | `GetMijnReservaties` |
| `POST` | `/api/klanten` | `RegistreerKlant` |
| `POST` | `/api/reservaties` | `MaakReservatie` |
| `PUT` | `/api/reservaties/{id}` | `WijzigReservatie` |
| `PATCH` | `/api/reservaties/{id}/status` | `AnnuleerReservatie` |

---

## Adaptive cards

Er zijn zeven adaptive cards, allemaal met afbeeldingen. Eigen beelden (logo, banner, conditie-iconen, statusiconen) staan in **Azure Blob Storage**. Kaartafbeeldingen komen rechtstreeks van **TCGdex**.

| # | Card | Inhoud | Afbeeldingen |
|---|---|---|---|
| 1 | **Welkom** | Begroeting, uitleg, snelknoppen "Zoek kaart" en "Mijn reservaties" | Logo en banner (Azure) |
| 2 | **Zoekresultaten** | Gevonden kaarten met naam, set, conditie en prijs, knop "Details" | Kleine kaartafbeelding (TCGdex) |
| 3 | **Kaartdetail** | Grote afbeelding, set, zeldzaamheid, voorraad, prijs, knop "Reserveer" | Grote kaartafbeelding (TCGdex), conditie-icoon (Azure) |
| 4 | **Registratieformulier** | Velden voor voornaam, achternaam, e-mail, telefoon | Logo (Azure) |
| 5 | **Reservatieformulier** | Aantal, ophaaldatum (`Input.Date`), opmerking | Kaartafbeelding (TCGdex) |
| 6 | **Reservatiebevestiging** | Ophaalcode, totaalprijs, ophaaldatum | Statusicoon en winkelfoto (Azure) |
| 7 | **Mijn reservaties** | Overzicht met status, knoppen "Wijzig" en "Annuleer" | Statusiconen (Azure), kaartminiaturen (TCGdex) |

>  Teams ondersteunt niet elk element van adaptive cards. We gebruiken daarom **schema-versie 1.5 zonder carousel** en testen elke card vroeg in Teams.

---

## Externe API: TCGdex

We halen **enkel de kaartafbeeldingen** op via de gratis, open-source [TCGdex-API](https://tcgdex.dev). Daarvoor is geen API key nodig.

- De aanroep gebeurt in de Core-laag via `ITcgDexService`, asynchroon met `HttpClient`.
- Per kaart bewaren we het externe kaart-id (`ExternKaartId`, bv. `swsh3-136`).

**Kaartgegevens ophalen**

```
GET https://api.tcgdex.net/v2/en/cards/{ExternKaartId}
```

**Afbeeldings-URL**

De response bevat een veld `image`. Daar plak je de kwaliteit en de extensie achter:

```
{image}/low.webp    → klein (245×337), voor zoekresultaten en miniaturen
{image}/high.webp   → groot (600×825), voor de kaartdetailpagina
```

Voorbeeld: `https://assets.tcgdex.net/en/swsh/swsh3/136/high.webp`

---

## Aan de slag

### Vereisten

- [.NET SDK](https://dotnet.microsoft.com/download)
- Visual Studio
- SQL Server (of LocalDB)
- [ngrok](https://ngrok.com/)
- Een OpenAI API key
- Toegang tot een Azure Bot met het Teams-kanaal geactiveerd
- Een Azure Storage-account (Blob Storage) voor de eigen afbeeldingen

### 1. Repository clonen

```bash
git clone <repo-url>
cd CardVault
```

### 2. Configuratie

Zet geheimen **nooit** in de repository. Gebruik `appsettings.Development.json` of [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) (beide staan in `.gitignore`).

**API-solution**

```json
{
  "ConnectionStrings": {
    "CardVaultDb": "Server=(localdb)\\MSSQLLocalDB;Database=CardVault;Trusted_Connection=True;"
  },
  "TcgDex": {
    "BaseUrl": "https://api.tcgdex.net/v2/en/"
  }
}
```

**Bot-solution**

```json
{
  "MicrosoftAppId": "<app-id van de Azure Bot>",
  "MicrosoftAppPassword": "<secret van de Azure Bot>",
  "OpenAI": {
    "ApiKey": "<jouw OpenAI key>",
    "Model": "<model>"
  },
  "CardVaultApi": {
    "BaseUrl": "https://localhost:<poort>/"
  },
  "BlobStorage": {
    "BaseUrl": "https://<storage-account>.blob.core.windows.net/<container>/"
  }
}
```

### 3. Database aanmaken

Vanuit de API-solution:

```bash
dotnet ef database update
```

Dit maakt de database aan en vult ze met de seed data (kaarten, sets en prijzen).

### 4. Starten

1. Start de **CardVault API**.
2. Start **Bot.API**.
3. Open een ngrok-tunnel naar de poort van Bot.API:
   ```bash
   ngrok http <poort-van-Bot.API>
   ```
4. Zet de messaging endpoint van de Azure Bot op `https://<ngrok-url>/api/messages`.
5. Open de bot in **Teams** en zeg hallo 

---

## Checklist requirements

| Requirement | Hoe CardVault eraan voldoet |
|---|---|
| Bot gekoppeld aan eigen .NET-API die leest én schrijft | CardVault-API met GET-, POST-, PUT- en PATCH-endpoints |
| Minstens 3 tabellen, minstens één één-op-veelrelatie | 4 tabellen, 3 één-op-veelrelaties |
| Alle tabellen gebruikt in de bot | Klant (registreren, opzoeken), Kaart (zoeken, details, sets), Reservatie en ReservatieLijn (reserveren, wijzigen, annuleren) |
| Layered architecture, repository pattern, asynchroon | API-, Core- en DAL-laag; generieke + specifieke repositories; `async`/`await` overal |
| Minstens 7 tool-functies | 9 tool-functies |
| Ophalen van data | 5 lees-functies |
| Toevoegen met minstens 5 velden | `MaakReservatie` (5 invoervelden + prijs en ophaalcode), ook `RegistreerKlant` |
| Wijzigen van data | `WijzigReservatie` en `AnnuleerReservatie` |
| Minstens 5 adaptive cards met afbeeldingen | 7 cards, elk met afbeeldingen |
| Afbeeldingen gehost op Azure of ander platform | Eigen beelden in Azure Blob Storage, kaartbeelden via TCGdex |
| Origineel, geen kopie van de Restaurant Bot | Eigen domein: kaartvoorraad met reservatielijnen en afbeeldingen uit een externe API |
| Drie solutions zoals in de lessen | AzureBot-solution, Bot-solution (Bot.API en Bot.Core), API-solution |
| AzureBot op Azure, rest lokaal via ngrok | Zie [Architectuur](#architectuur) |
| Demo in Teams | Teams-kanaal op de Azure Bot |

---

## Team

| Rol | Naam |
|---|---|
| Teamlid 1 | Arne Van Gorp |
| Teamlid 2 | Wesley Steijvers Wolfs |

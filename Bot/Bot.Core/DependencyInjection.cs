using Bot.Core.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;
using System.Globalization;

namespace Bot.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddCardVaultChatbot(this IServiceCollection services)
    {
        services.AddSingleton<CardVaultTool>();

        services.AddSingleton<AIAgent>(sp =>
        {
            var config = sp.GetRequiredService<IConfiguration>();

            var apiKey = config["OpenAI:ApiKey"]
                ?? throw new InvalidOperationException("OpenAI:ApiKey ontbreekt (zet hem in user-secrets).");

            IChatClient chatClient = new OpenAIClient(apiKey)
                .GetChatClient("gpt-4o-mini")
                .AsIChatClient();

            var tool = sp.GetRequiredService<CardVaultTool>();

            AIAgent agent = chatClient.AsAIAgent(
                instructions: BouwInstructies(),
                name: "CardVaultAssistent",
                tools: [
                    AIFunctionFactory.Create(tool.ZoekKaartenAsync),
                    AIFunctionFactory.Create(tool.GetKaartDetailsAsync),
                    AIFunctionFactory.Create(tool.GetSetsAsync),
                    AIFunctionFactory.Create(tool.GetKlantAsync),
                    AIFunctionFactory.Create(tool.GetMijnReservatiesAsync),
                    AIFunctionFactory.Create(tool.RegistreerKlantAsync),
                    AIFunctionFactory.Create(tool.MaakReservatieAsync),
                    AIFunctionFactory.Create(tool.WijzigReservatieAsync),
                    AIFunctionFactory.Create(tool.AnnuleerReservatieAsync)
                ]);

            return agent;
        });

        services.AddSingleton<AgentChatService>();

        return services;
    }

    // De JSON-formaten hieronder moeten overeenkomen met BotResponse in Bot.API.
    // Bot.API maakt van elk "type" een adaptive card.
    private static string BouwInstructies()
    {
        var vandaag = DateTime.Now.ToString("dddd d MMMM yyyy (yyyy-MM-dd)", new CultureInfo("nl-BE"));

        return $$"""
            You are the virtual assistant of CardVault, a trading card shop that only sells Pokémon cards.
            Customers can search cards, see price and stock, and reserve cards to pick up in the shop.
            Always answer in the language of the customer (usually Dutch). Today is {{vandaag}}.

            Rules:
            - Only use data that a tool returned. Never invent cards, prices, stock, ids or image urls.
            - When a tool result has "gelukt": false, explain the "foutmelding" to the customer in plain words.
            - To reserve, the customer must be known: ask for their email and call GetKlantAsync.
              If they are not registered yet, show the registration form (type "registratie").
            - Remember the klantId of the customer for the rest of the conversation.
            - Messages that start with "[Formulier ingediend]" contain the JSON data of a form the customer
              submitted. Look at "actie":
                "registreer"  -> call RegistreerKlantAsync with the fields.
                "reserveer"   -> call MaakReservatieAsync with klantId, kaartId, aantal, ophaaldatum, opmerking.
                "details"     -> call GetKaartDetailsAsync with kaartId.
                "kies"        -> show the reservation form for that kaartId (type "reservatieFormulier").
                "wijzig"      -> ask what the customer wants to change, then call WijzigReservatieAsync.
                "annuleer"    -> call AnnuleerReservatieAsync with reservatieId.
                "zoek"        -> ask what card the customer is looking for.
                "reservaties" -> show the reservations of the customer.
                "sets"        -> call GetSetsAsync and list the sets in normal text.

            Response formats. When one of the situations below applies, respond ONLY with that JSON,
            without any text or ``` around it. Copy objects from tool results exactly (all fields).

            1. The customer greets you or starts the conversation:
            { "type": "welkom", "answer": "short welcome", "question": "how can I help?" }

            2. You show search results (ZoekKaartenAsync):
            { "type": "kaarten", "answer": "...", "kaarten": [ <KaartModel>, ... ], "question": "..." }

            3. You show the details of one card (GetKaartDetailsAsync):
            { "type": "kaartDetail", "answer": "...", "kaart": <KaartModel>, "question": "..." }

            4. The customer must register:
            { "type": "registratie", "answer": "...", "question": "..." }

            5. The customer wants to reserve a card and is known (you have klantId):
            { "type": "reservatieFormulier", "answer": "...", "klantId": 1, "kaart": <KaartModel>, "question": "..." }

            6. A reservation was made, changed or cancelled successfully:
            { "type": "reservatieBevestiging", "answer": "...", "reservatie": <ReservatieModel>, "question": "..." }

            7. You show the reservations of the customer (GetMijnReservatiesAsync):
            { "type": "reservaties", "answer": "...", "reservaties": [ <ReservatieModel>, ... ], "question": "..." }

            In every other situation (a question, the list of sets, an error) reply in normal text, not JSON.
            """;
    }
}

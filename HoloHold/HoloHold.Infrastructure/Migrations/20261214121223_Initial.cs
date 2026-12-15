using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HoloHold.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExternalCardId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SetName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rarity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cards", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PickupDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PickupCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiscountPercentage = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CardReservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservationId = table.Column<int>(type: "int", nullable: false),
                    CardId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    PriceAtReservation = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CardReservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CardReservations_Cards_CardId",
                        column: x => x.CardId,
                        principalTable: "Cards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CardReservations_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Cards",
                columns: new[] { "Id", "CardNumber", "Condition", "ExternalCardId", "Name", "Price", "Rarity", "SetName", "Stock" },
                values: new object[,]
                {
                    { 1, "199/165", "NearMint", "sv03.5-199", "Charizard ex", 139.99m, "Special illustration rare", "151", 1 },
                    { 2, "223/197", "NearMint", "sv03-223", "Charizard ex", 84.99m, "Special illustration rare", "Obsidian Flames", 1 },
                    { 3, "125/94", "NearMint", "me02-125", "Mega Charizard X ex", 249.99m, "Special illustration rare", "Phantasmal Flames", 2 },
                    { 4, "238/191", "NearMint", "sv08-238", "Pikachu ex", 349.99m, "Special illustration rare", "Surging Sparks", 1 },
                    { 5, "188/185", "NearMint", "swsh4-188", "Pikachu VMAX", 179.99m, "Secret Rare", "Vivid Voltage", 1 },
                    { 6, "179/131", "NearMint", "sv08.5-179", "Pikachu ex", 99.99m, "Hyper rare", "Prismatic Evolutions", 2 },
                    { 7, "218/203", "NearMint", "swsh7-218", "Rayquaza VMAX", 599.99m, "Secret Rare", "Evolving Skies", 1 },
                    { 8, "194/203", "NearMint", "swsh7-194", "Rayquaza V", 159.99m, "Ultra Rare", "Evolving Skies", 1 },
                    { 9, "TG29/30", "NearMint", "swsh12tg-TG29", "Rayquaza VMAX", 49.99m, "Secret Rare", "Silver Tempest Trainer Gallery", 1 },
                    { 10, "215/203", "NearMint", "swsh7-215", "Umbreon VMAX", 1299.99m, "Secret Rare", "Evolving Skies", 1 },
                    { 11, "215/203", "Mint", "swsh7-215", "Umbreon VMAX", 1429.99m, "Secret Rare", "Evolving Skies", 1 },
                    { 12, "215/203", "Excellent", "swsh7-215", "Umbreon VMAX", 1104.99m, "Secret Rare", "Evolving Skies", 1 },
                    { 13, "212/203", "NearMint", "swsh7-212", "Sylveon VMAX", 259.99m, "Secret Rare", "Evolving Skies", 2 },
                    { 14, "212/203", "Excellent", "swsh7-212", "Sylveon VMAX", 219.99m, "Secret Rare", "Evolving Skies", 1 },
                    { 15, "209/203", "NearMint", "swsh7-209", "Glaceon VMAX", 229.99m, "Secret Rare", "Evolving Skies", 1 },
                    { 16, "209/203", "Excellent", "swsh7-209", "Glaceon VMAX", 194.99m, "Secret Rare", "Evolving Skies", 1 },
                    { 17, "205/203", "NearMint", "swsh7-205", "Leafeon VMAX", 219.99m, "Secret Rare", "Evolving Skies", 1 },
                    { 18, "205/203", "Excellent", "swsh7-205", "Leafeon VMAX", 184.99m, "Secret Rare", "Evolving Skies", 1 },
                    { 19, "207/203", "NearMint", "swsh7-207", "Gyarados VMAX", 49.99m, "Secret Rare", "Evolving Skies", 1 },
                    { 20, "189/203", "NearMint", "swsh7-189", "Umbreon V", 299.99m, "Ultra Rare", "Evolving Skies", 1 },
                    { 21, "189/203", "Excellent", "swsh7-189", "Umbreon V", 254.99m, "Ultra Rare", "Evolving Skies", 2 },
                    { 22, "192/203", "NearMint", "swsh7-192", "Dragonite V", 179.99m, "Ultra Rare", "Evolving Skies", 1 },
                    { 23, "192/203", "Excellent", "swsh7-192", "Dragonite V", 154.99m, "Ultra Rare", "Evolving Skies", 2 },
                    { 24, "184/203", "NearMint", "swsh7-184", "Sylveon V", 109.99m, "Ultra Rare", "Evolving Skies", 2 },
                    { 25, "184/203", "Excellent", "swsh7-184", "Sylveon V", 93.99m, "Ultra Rare", "Evolving Skies", 1 },
                    { 26, "180/203", "NearMint", "swsh7-180", "Espeon V", 89.99m, "Ultra Rare", "Evolving Skies", 2 },
                    { 27, "180/203", "Excellent", "swsh7-180", "Espeon V", 75.99m, "Ultra Rare", "Evolving Skies", 4 },
                    { 28, "175/203", "NearMint", "swsh7-175", "Glaceon V", 119.99m, "Ultra Rare", "Evolving Skies", 2 },
                    { 29, "175/203", "Excellent", "swsh7-175", "Glaceon V", 99.99m, "Ultra Rare", "Evolving Skies", 3 },
                    { 30, "167/203", "NearMint", "swsh7-167", "Leafeon V", 99.99m, "Ultra Rare", "Evolving Skies", 2 },
                    { 31, "167/203", "Excellent", "swsh7-167", "Leafeon V", 84.99m, "Ultra Rare", "Evolving Skies", 2 },
                    { 32, "196/203", "NearMint", "swsh7-196", "Noivern V", 44.99m, "Ultra Rare", "Evolving Skies", 3 },
                    { 33, "220/203", "NearMint", "swsh7-220", "Duraludon VMAX", 49.99m, "Secret Rare", "Evolving Skies", 1 },
                    { 34, "269/264", "NearMint", "swsh8-269", "Mew VMAX", 179.99m, "Secret Rare", "Fusion Strike", 1 },
                    { 35, "269/264", "Excellent", "swsh8-269", "Mew VMAX", 154.99m, "Secret Rare", "Fusion Strike", 2 },
                    { 36, "270/264", "NearMint", "swsh8-270", "Espeon VMAX", 329.99m, "Secret Rare", "Fusion Strike", 1 },
                    { 37, "270/264", "Mint", "swsh8-270", "Espeon VMAX", 364.99m, "Secret Rare", "Fusion Strike", 2 },
                    { 38, "271/264", "NearMint", "swsh8-271", "Gengar VMAX", 399.99m, "Secret Rare", "Fusion Strike", 2 },
                    { 39, "271/264", "Excellent", "swsh8-271", "Gengar VMAX", 339.99m, "Secret Rare", "Fusion Strike", 2 },
                    { 40, "251/264", "NearMint", "swsh8-251", "Mew V", 59.99m, "Ultra Rare", "Fusion Strike", 1 },
                    { 41, "251/264", "Excellent", "swsh8-251", "Mew V", 50.99m, "Ultra Rare", "Fusion Strike", 4 },
                    { 42, "201/198", "NearMint", "swsh6-201", "Blaziken VMAX", 109.99m, "Secret Rare", "Chilling Reign", 1 },
                    { 43, "201/198", "Excellent", "swsh6-201", "Blaziken VMAX", 93.99m, "Secret Rare", "Chilling Reign", 4 },
                    { 44, "205/198", "NearMint", "swsh6-205", "Shadow Rider Calyrex VMAX", 79.99m, "Secret Rare", "Chilling Reign", 1 },
                    { 45, "205/198", "Excellent", "swsh6-205", "Shadow Rider Calyrex VMAX", 67.99m, "Secret Rare", "Chilling Reign", 3 },
                    { 46, "203/198", "NearMint", "swsh6-203", "Ice Rider Calyrex VMAX", 59.99m, "Secret Rare", "Chilling Reign", 3 },
                    { 47, "203/198", "Excellent", "swsh6-203", "Ice Rider Calyrex VMAX", 50.99m, "Secret Rare", "Chilling Reign", 2 },
                    { 48, "177/198", "NearMint", "swsh6-177", "Galarian Moltres V", 54.99m, "Ultra Rare", "Chilling Reign", 1 },
                    { 49, "174/198", "NearMint", "swsh6-174", "Galarian Zapdos V", 44.99m, "Ultra Rare", "Chilling Reign", 1 },
                    { 50, "172/198", "NearMint", "swsh6-172", "Shadow Rider Calyrex V", 59.99m, "Ultra Rare", "Chilling Reign", 2 },
                    { 51, "172/198", "Excellent", "swsh6-172", "Shadow Rider Calyrex V", 50.99m, "Ultra Rare", "Chilling Reign", 3 },
                    { 52, "168/198", "NearMint", "swsh6-168", "Galarian Rapidash V", 49.99m, "Ultra Rare", "Chilling Reign", 1 },
                    { 53, "183/198", "NearMint", "swsh6-183", "Blissey V", 49.99m, "Ultra Rare", "Chilling Reign", 2 },
                    { 54, "155/163", "NearMint", "swsh5-155", "Tyranitar V", 119.99m, "Ultra Rare", "Battle Styles", 1 },
                    { 55, "155/163", "Excellent", "swsh5-155", "Tyranitar V", 99.99m, "Ultra Rare", "Battle Styles", 4 },
                    { 56, "168/163", "NearMint", "swsh5-168", "Single Strike Urshifu VMAX", 59.99m, "Secret Rare", "Battle Styles", 3 },
                    { 57, "168/163", "Excellent", "swsh5-168", "Single Strike Urshifu VMAX", 50.99m, "Secret Rare", "Battle Styles", 4 },
                    { 58, "170/163", "NearMint", "swsh5-170", "Rapid Strike Urshifu VMAX", 59.99m, "Secret Rare", "Battle Styles", 3 },
                    { 59, "170/163", "Excellent", "swsh5-170", "Rapid Strike Urshifu VMAX", 50.99m, "Secret Rare", "Battle Styles", 2 },
                    { 60, "146/163", "NearMint", "swsh5-146", "Empoleon V", 59.99m, "Ultra Rare", "Battle Styles", 3 },
                    { 61, "146/163", "Excellent", "swsh5-146", "Empoleon V", 50.99m, "Ultra Rare", "Battle Styles", 3 },
                    { 62, "172/189", "NearMint", "swsh10-172", "Machamp V", 44.99m, "Ultra Rare", "Astral Radiance", 2 },
                    { 63, "186/196", "NearMint", "swsh11-186", "Giratina V", 449.99m, "Ultra Rare", "Lost Origin", 2 },
                    { 64, "186/196", "Mint", "swsh11-186", "Giratina V", 494.99m, "Ultra Rare", "Lost Origin", 1 },
                    { 65, "186/196", "Excellent", "swsh11-186", "Giratina V", 379.99m, "Ultra Rare", "Lost Origin", 1 },
                    { 66, "212/196", "NearMint", "swsh11-212", "Giratina VSTAR", 69.99m, "Secret Rare", "Lost Origin", 2 },
                    { 67, "212/196", "Excellent", "swsh11-212", "Giratina VSTAR", 59.99m, "Secret Rare", "Lost Origin", 2 },
                    { 68, "180/196", "NearMint", "swsh11-180", "Aerodactyl V", 69.99m, "Ultra Rare", "Lost Origin", 4 },
                    { 69, "180/196", "Excellent", "swsh11-180", "Aerodactyl V", 59.99m, "Ultra Rare", "Lost Origin", 4 },
                    { 70, "186/195", "NearMint", "swsh12-186", "Lugia V", 299.99m, "Ultra Rare", "Silver Tempest", 2 },
                    { 71, "186/195", "Excellent", "swsh12-186", "Lugia V", 254.99m, "Ultra Rare", "Silver Tempest", 1 },
                    { 72, "211/195", "NearMint", "swsh12-211", "Lugia VSTAR", 59.99m, "Secret Rare", "Silver Tempest", 3 },
                    { 73, "211/195", "Excellent", "swsh12-211", "Lugia VSTAR", 50.99m, "Secret Rare", "Silver Tempest", 1 },
                    { 74, "GG69/70", "NearMint", "swsh12.5gg-GG69", "Giratina VSTAR", 179.99m, "Secret Rare", "Crown Zenith Galarian Gallery", 1 },
                    { 75, "GG69/70", "Mint", "swsh12.5gg-GG69", "Giratina VSTAR", 199.99m, "Secret Rare", "Crown Zenith Galarian Gallery", 1 },
                    { 76, "GG70/70", "NearMint", "swsh12.5gg-GG70", "Arceus VSTAR", 59.99m, "Secret Rare", "Crown Zenith Galarian Gallery", 3 },
                    { 77, "GG70/70", "Excellent", "swsh12.5gg-GG70", "Arceus VSTAR", 50.99m, "Secret Rare", "Crown Zenith Galarian Gallery", 4 },
                    { 78, "GG44/70", "NearMint", "swsh12.5gg-GG44", "Mewtwo VSTAR", 54.99m, "Ultra Rare", "Crown Zenith Galarian Gallery", 3 },
                    { 79, "GG67/70", "NearMint", "swsh12.5gg-GG67", "Origin Forme Palkia VSTAR", 44.99m, "Secret Rare", "Crown Zenith Galarian Gallery", 1 },
                    { 80, "TG23/30", "NearMint", "swsh9tg-TG23", "Umbreon VMAX", 149.99m, "Ultra Rare", "Brilliant Stars Trainer Gallery", 1 },
                    { 81, "TG23/30", "Excellent", "swsh9tg-TG23", "Umbreon VMAX", 129.99m, "Ultra Rare", "Brilliant Stars Trainer Gallery", 2 },
                    { 82, "TG22/30", "NearMint", "swsh9tg-TG22", "Umbreon V", 59.99m, "Ultra Rare", "Brilliant Stars Trainer Gallery", 2 },
                    { 83, "TG22/30", "Excellent", "swsh9tg-TG22", "Umbreon V", 50.99m, "Ultra Rare", "Brilliant Stars Trainer Gallery", 4 },
                    { 84, "TG15/30", "NearMint", "swsh9tg-TG15", "Sylveon VMAX", 59.99m, "Ultra Rare", "Brilliant Stars Trainer Gallery", 4 },
                    { 85, "TG15/30", "Excellent", "swsh9tg-TG15", "Sylveon VMAX", 50.99m, "Ultra Rare", "Brilliant Stars Trainer Gallery", 4 },
                    { 86, "TG30/30", "NearMint", "swsh11tg-TG30", "Mew VMAX", 49.99m, "Secret Rare", "Lost Origin Trainer Gallery", 2 },
                    { 87, "SV69/94", "NearMint", "sma-SV69", "Umbreon-GX", 119.99m, "Shiny rare", "Hidden Fates Shiny Vault", 2 },
                    { 88, "SV69/94", "Excellent", "sma-SV69", "Umbreon-GX", 99.99m, "Shiny rare", "Hidden Fates Shiny Vault", 2 },
                    { 89, "SV59/94", "NearMint", "sma-SV59", "Mewtwo-GX", 69.99m, "Shiny rare", "Hidden Fates Shiny Vault", 2 },
                    { 90, "SV59/94", "Excellent", "sma-SV59", "Mewtwo-GX", 59.99m, "Shiny rare", "Hidden Fates Shiny Vault", 3 },
                    { 91, "SV60/94", "NearMint", "sma-SV60", "Espeon-GX", 69.99m, "Shiny rare", "Hidden Fates Shiny Vault", 4 },
                    { 92, "SV60/94", "Excellent", "sma-SV60", "Espeon-GX", 59.99m, "Shiny rare", "Hidden Fates Shiny Vault", 4 },
                    { 93, "SV76/94", "NearMint", "sma-SV76", "Sylveon-GX", 59.99m, "Shiny rare", "Hidden Fates Shiny Vault", 3 },
                    { 94, "SV76/94", "Excellent", "sma-SV76", "Sylveon-GX", 50.99m, "Shiny rare", "Hidden Fates Shiny Vault", 2 },
                    { 95, "SV56/94", "NearMint", "sma-SV56", "Greninja-GX", 49.99m, "Shiny rare", "Hidden Fates Shiny Vault", 2 },
                    { 96, "SV119/122", "NearMint", "swsh4.5sv-SV119", "Ditto VMAX", 59.99m, "Shiny rare VMAX", "Shining Fates Shiny Vault", 4 },
                    { 97, "SV119/122", "Excellent", "swsh4.5sv-SV119", "Ditto VMAX", 50.99m, "Shiny rare VMAX", "Shining Fates Shiny Vault", 1 },
                    { 98, "CC015/25", "NearMint", "cel25cc-CC015", "Umbreon ☆", 69.99m, "Classic Collection", "Celebrations Classic Collection", 1 },
                    { 99, "CC015/25", "Excellent", "cel25cc-CC015", "Umbreon ☆", 59.99m, "Classic Collection", "Celebrations Classic Collection", 1 },
                    { 100, "170/181", "NearMint", "sm9-170", "Latias & Latios GX", 249.99m, "Ultra Rare", "Team Up", 1 },
                    { 101, "170/181", "Excellent", "sm9-170", "Latias & Latios GX", 209.99m, "Ultra Rare", "Team Up", 1 },
                    { 102, "165/181", "NearMint", "sm9-165", "Gengar & Mimikyu GX", 149.99m, "Ultra Rare", "Team Up", 2 },
                    { 103, "165/181", "Excellent", "sm9-165", "Gengar & Mimikyu GX", 129.99m, "Ultra Rare", "Team Up", 1 },
                    { 104, "222/236", "NearMint", "sm11-222", "Mewtwo & Mew GX", 149.99m, "Ultra Rare", "Unified Minds", 2 },
                    { 105, "222/236", "Excellent", "sm11-222", "Mewtwo & Mew GX", 129.99m, "Ultra Rare", "Unified Minds", 2 },
                    { 106, "226/236", "NearMint", "sm11-226", "Mega Sableye & Tyranitar GX", 99.99m, "Ultra Rare", "Unified Minds", 4 },
                    { 107, "226/236", "Excellent", "sm11-226", "Mega Sableye & Tyranitar GX", 84.99m, "Ultra Rare", "Unified Minds", 3 },
                    { 108, "221/236", "NearMint", "sm11-221", "Raichu & Alolan Raichu GX", 69.99m, "Ultra Rare", "Unified Minds", 1 },
                    { 109, "221/236", "Excellent", "sm11-221", "Raichu & Alolan Raichu GX", 59.99m, "Ultra Rare", "Unified Minds", 1 },
                    { 110, "221/236", "NearMint", "sm12-221", "Arceus & Dialga & Palkia GX", 179.99m, "Ultra Rare", "Cosmic Eclipse", 2 },
                    { 111, "221/236", "Excellent", "sm12-221", "Arceus & Dialga & Palkia GX", 154.99m, "Ultra Rare", "Cosmic Eclipse", 2 },
                    { 112, "226/236", "NearMint", "sm12-226", "Mega Lopunny & Jigglypuff GX", 119.99m, "Ultra Rare", "Cosmic Eclipse", 1 },
                    { 113, "226/236", "Excellent", "sm12-226", "Mega Lopunny & Jigglypuff GX", 99.99m, "Ultra Rare", "Cosmic Eclipse", 3 },
                    { 114, "215/236", "NearMint", "sm12-215", "Blastoise & Piplup GX", 59.99m, "Ultra Rare", "Cosmic Eclipse", 4 },
                    { 115, "215/236", "Excellent", "sm12-215", "Blastoise & Piplup GX", 50.99m, "Ultra Rare", "Cosmic Eclipse", 2 },
                    { 116, "205/214", "NearMint", "sm10-205", "Gardevoir & Sylveon GX", 119.99m, "Ultra Rare", "Unbroken Bonds", 2 },
                    { 117, "205/214", "Excellent", "sm10-205", "Gardevoir & Sylveon GX", 99.99m, "Ultra Rare", "Unbroken Bonds", 1 },
                    { 118, "201/214", "NearMint", "sm10-201", "Greninja & Zoroark GX", 79.99m, "Ultra Rare", "Unbroken Bonds", 3 },
                    { 119, "201/214", "Excellent", "sm10-201", "Greninja & Zoroark GX", 67.99m, "Ultra Rare", "Unbroken Bonds", 2 },
                    { 120, "245/198", "NearMint", "sv01-245", "Gardevoir ex", 44.99m, "Special illustration rare", "Scarlet & Violet", 1 },
                    { 121, "269/193", "NearMint", "sv02-269", "Iono", 69.99m, "Special illustration rare", "Paldea Evolved", 3 },
                    { 122, "269/193", "Mint", "sv02-269", "Iono", 76.99m, "Special illustration rare", "Paldea Evolved", 2 },
                    { 123, "203/193", "NearMint", "sv02-203", "Magikarp", 69.99m, "Illustration rare", "Paldea Evolved", 2 },
                    { 124, "203/193", "Excellent", "sv02-203", "Magikarp", 59.99m, "Illustration rare", "Paldea Evolved", 3 },
                    { 125, "198/165", "NearMint", "sv03.5-198", "Venusaur ex", 69.99m, "Special illustration rare", "151", 2 },
                    { 126, "198/165", "Excellent", "sv03.5-198", "Venusaur ex", 59.99m, "Special illustration rare", "151", 1 },
                    { 127, "200/165", "NearMint", "sv03.5-200", "Blastoise ex", 74.99m, "Special illustration rare", "151", 3 },
                    { 128, "200/165", "Mint", "sv03.5-200", "Blastoise ex", 81.99m, "Special illustration rare", "151", 4 },
                    { 129, "201/165", "NearMint", "sv03.5-201", "Alakazam ex", 44.99m, "Special illustration rare", "151", 1 },
                    { 130, "203/165", "NearMint", "sv03.5-203", "Erika's Invitation", 69.99m, "Special illustration rare", "151", 1 },
                    { 131, "203/165", "Excellent", "sv03.5-203", "Erika's Invitation", 59.99m, "Special illustration rare", "151", 3 },
                    { 132, "205/165", "NearMint", "sv03.5-205", "Mew ex", 49.99m, "Hyper rare", "151", 3 },
                    { 133, "251/182", "NearMint", "sv04-251", "Roaring Moon ex", 49.99m, "Special illustration rare", "Paradox Rift", 2 },
                    { 134, "245/182", "NearMint", "sv04-245", "Garchomp ex", 39.99m, "Special illustration rare", "Paradox Rift", 1 },
                    { 135, "232/91", "NearMint", "sv04.5-232", "Mew ex", 69.99m, "Special illustration rare", "Paldean Fates", 2 },
                    { 136, "232/91", "Mint", "sv04.5-232", "Mew ex", 76.99m, "Special illustration rare", "Paldean Fates", 1 },
                    { 137, "205/162", "NearMint", "sv05-205", "Walking Wake ex", 39.99m, "Special illustration rare", "Temporal Forces", 1 },
                    { 138, "214/167", "NearMint", "sv06-214", "Greninja ex", 159.99m, "Special illustration rare", "Twilight Masquerade", 2 },
                    { 139, "214/167", "Mint", "sv06-214", "Greninja ex", 174.99m, "Special illustration rare", "Twilight Masquerade", 1 },
                    { 140, "214/167", "Excellent", "sv06-214", "Greninja ex", 134.99m, "Special illustration rare", "Twilight Masquerade", 1 },
                    { 141, "170/142", "NearMint", "sv07-170", "Terapagos ex", 49.99m, "Special illustration rare", "Stellar Crown", 2 },
                    { 142, "172/142", "NearMint", "sv07-172", "Lacey", 49.99m, "Special illustration rare", "Stellar Crown", 4 },
                    { 143, "239/191", "NearMint", "sv08-239", "Latias ex", 119.99m, "Special illustration rare", "Surging Sparks", 1 },
                    { 144, "239/191", "Excellent", "sv08-239", "Latias ex", 99.99m, "Special illustration rare", "Surging Sparks", 3 },
                    { 145, "237/191", "NearMint", "sv08-237", "Milotic ex", 59.99m, "Special illustration rare", "Surging Sparks", 4 },
                    { 146, "237/191", "Excellent", "sv08-237", "Milotic ex", 50.99m, "Special illustration rare", "Surging Sparks", 2 },
                    { 147, "161/131", "NearMint", "sv08.5-161", "Umbreon ex", 1099.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 148, "161/131", "Mint", "sv08.5-161", "Umbreon ex", 1209.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 149, "161/131", "Excellent", "sv08.5-161", "Umbreon ex", 934.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 150, "156/131", "NearMint", "sv08.5-156", "Sylveon ex", 299.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 151, "156/131", "Mint", "sv08.5-156", "Sylveon ex", 329.99m, "Special illustration rare", "Prismatic Evolutions", 2 },
                    { 152, "156/131", "Excellent", "sv08.5-156", "Sylveon ex", 254.99m, "Special illustration rare", "Prismatic Evolutions", 2 },
                    { 153, "155/131", "NearMint", "sv08.5-155", "Espeon ex", 299.99m, "Special illustration rare", "Prismatic Evolutions", 2 },
                    { 154, "155/131", "Excellent", "sv08.5-155", "Espeon ex", 254.99m, "Special illustration rare", "Prismatic Evolutions", 2 },
                    { 155, "167/131", "NearMint", "sv08.5-167", "Eevee ex", 149.99m, "Special illustration rare", "Prismatic Evolutions", 2 },
                    { 156, "167/131", "Mint", "sv08.5-167", "Eevee ex", 164.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 157, "150/131", "NearMint", "sv08.5-150", "Glaceon ex", 179.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 158, "150/131", "Excellent", "sv08.5-150", "Glaceon ex", 154.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 159, "149/131", "NearMint", "sv08.5-149", "Vaporeon ex", 159.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 160, "149/131", "Excellent", "sv08.5-149", "Vaporeon ex", 134.99m, "Special illustration rare", "Prismatic Evolutions", 2 },
                    { 161, "153/131", "NearMint", "sv08.5-153", "Jolteon ex", 149.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 162, "153/131", "Excellent", "sv08.5-153", "Jolteon ex", 129.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 163, "146/131", "NearMint", "sv08.5-146", "Flareon ex", 139.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 164, "146/131", "Excellent", "sv08.5-146", "Flareon ex", 119.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 165, "144/131", "NearMint", "sv08.5-144", "Leafeon ex", 159.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 166, "144/131", "Excellent", "sv08.5-144", "Leafeon ex", 134.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 167, "165/131", "NearMint", "sv08.5-165", "Dragapult ex", 49.99m, "Special illustration rare", "Prismatic Evolutions", 2 },
                    { 168, "169/131", "NearMint", "sv08.5-169", "Terapagos ex", 49.99m, "Special illustration rare", "Prismatic Evolutions", 1 },
                    { 169, "184/159", "NearMint", "sv09-184", "Lillie's Clefairy ex", 89.99m, "Special illustration rare", "Journey Together", 1 },
                    { 170, "184/159", "Mint", "sv09-184", "Lillie's Clefairy ex", 98.99m, "Special illustration rare", "Journey Together", 3 },
                    { 171, "185/159", "NearMint", "sv09-185", "N's Zoroark ex", 79.99m, "Special illustration rare", "Journey Together", 1 },
                    { 172, "185/159", "Excellent", "sv09-185", "N's Zoroark ex", 67.99m, "Special illustration rare", "Journey Together", 2 },
                    { 173, "186/159", "NearMint", "sv09-186", "Hop's Zacian ex", 49.99m, "Special illustration rare", "Journey Together", 3 },
                    { 174, "187/159", "NearMint", "sv09-187", "Salamence ex", 44.99m, "Special illustration rare", "Journey Together", 4 },
                    { 175, "231/182", "NearMint", "sv10-231", "Team Rocket's Mewtwo ex", 149.99m, "Special illustration rare", "Destined Rivals", 1 },
                    { 176, "231/182", "Mint", "sv10-231", "Team Rocket's Mewtwo ex", 164.99m, "Special illustration rare", "Destined Rivals", 1 },
                    { 177, "231/182", "Excellent", "sv10-231", "Team Rocket's Mewtwo ex", 129.99m, "Special illustration rare", "Destined Rivals", 2 },
                    { 178, "230/182", "NearMint", "sv10-230", "Ethan's Ho-Oh ex", 119.99m, "Special illustration rare", "Destined Rivals", 1 },
                    { 179, "230/182", "Excellent", "sv10-230", "Ethan's Ho-Oh ex", 99.99m, "Special illustration rare", "Destined Rivals", 4 },
                    { 180, "232/182", "NearMint", "sv10-232", "Cynthia's Garchomp ex", 79.99m, "Special illustration rare", "Destined Rivals", 4 },
                    { 181, "232/182", "Excellent", "sv10-232", "Cynthia's Garchomp ex", 67.99m, "Special illustration rare", "Destined Rivals", 2 },
                    { 182, "229/182", "NearMint", "sv10-229", "Team Rocket's Moltres ex", 49.99m, "Special illustration rare", "Destined Rivals", 1 },
                    { 183, "166/86", "NearMint", "sv10.5b-166", "Zekrom ex", 89.99m, "Special illustration rare", "Black Bolt", 1 },
                    { 184, "166/86", "Mint", "sv10.5b-166", "Zekrom ex", 98.99m, "Special illustration rare", "Black Bolt", 4 },
                    { 185, "166/86", "NearMint", "sv10.5w-166", "Reshiram ex", 79.99m, "Special illustration rare", "White Flare", 3 },
                    { 186, "166/86", "Mint", "sv10.5w-166", "Reshiram ex", 87.99m, "Special illustration rare", "White Flare", 4 },
                    { 187, "171/86", "NearMint", "sv10.5w-171", "Hilda", 69.99m, "Special illustration rare", "White Flare", 4 },
                    { 188, "171/86", "Excellent", "sv10.5w-171", "Hilda", 59.99m, "Special illustration rare", "White Flare", 4 },
                    { 189, "178/132", "NearMint", "me01-178", "Mega Gardevoir ex", 79.99m, "Special illustration rare", "Mega Evolution", 1 },
                    { 190, "178/132", "Mint", "me01-178", "Mega Gardevoir ex", 87.99m, "Special illustration rare", "Mega Evolution", 1 },
                    { 191, "179/132", "NearMint", "me01-179", "Mega Lucario ex", 69.99m, "Special illustration rare", "Mega Evolution", 1 },
                    { 192, "184/132", "NearMint", "me01-184", "Lillie's Determination", 59.99m, "Special illustration rare", "Mega Evolution", 4 },
                    { 193, "129/94", "NearMint", "me02-129", "Dawn", 59.99m, "Special illustration rare", "Phantasmal Flames", 3 },
                    { 194, "161/181", "NearMint", "sm9-161", "Magikarp & Wailord GX", 149.99m, "Ultra Rare", "Team Up", 1 },
                    { 195, "192/214", "NearMint", "sm10-192", "Pheromosa & Buzzwole GX", 49.99m, "Ultra Rare", "Unbroken Bonds", 2 },
                    { 196, "199/214", "NearMint", "sm10-199", "Marshadow & Machamp GX", 49.99m, "Ultra Rare", "Unbroken Bonds", 2 },
                    { 197, "218/236", "NearMint", "sm11-218", "Slowpoke & Psyduck GX", 59.99m, "Ultra Rare", "Unified Minds", 2 },
                    { 198, "181/132", "NearMint", "me01-181", "Mega Latias ex", 59.99m, "Special illustration rare", "Mega Evolution", 4 },
                    { 199, "153/163", "NearMint", "swsh5-153", "Rapid Strike Urshifu V", 49.99m, "Ultra Rare", "Battle Styles", 2 },
                    { 200, "151/163", "NearMint", "swsh5-151", "Single Strike Urshifu V", 49.99m, "Ultra Rare", "Battle Styles", 4 },
                    { 201, "98/98", "NearMint", "xy7-98", "M Rayquaza EX", 74.99m, "Secret Rare", "Ancient Origins", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CardReservations_CardId",
                table: "CardReservations",
                column: "CardId");

            migrationBuilder.CreateIndex(
                name: "IX_CardReservations_ReservationId",
                table: "CardReservations",
                column: "ReservationId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CustomerId",
                table: "Reservations",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_PickupCode",
                table: "Reservations",
                column: "PickupCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CardReservations");

            migrationBuilder.DropTable(
                name: "Cards");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}

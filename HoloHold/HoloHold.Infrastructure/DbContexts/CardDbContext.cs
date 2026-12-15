using HoloHold.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HoloHold.Infrastructure.DbContexts
{
    public class CardDbContext(DbContextOptions<CardDbContext> options) : DbContext(options)
    {
        public DbSet<Card> Cards { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<CardReservation> CardReservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Store the condition as text ("NearMint") instead of a number
            modelBuilder.Entity<Card>().Property(c => c.Condition).HasConversion<string>();

            // A unique index needs a fixed length (SQL Server can't index nvarchar(max))
            modelBuilder.Entity<Customer>().Property(c => c.Email).HasMaxLength(100);
            modelBuilder.Entity<Customer>().HasIndex(c => c.Email).IsUnique();

            modelBuilder.Entity<Reservation>().Property(r => r.PickupCode).HasMaxLength(10);
            modelBuilder.Entity<Reservation>().HasIndex(r => r.PickupCode).IsUnique();

            // Optional customer: guests have no CustomerId.
            // Deleting a customer keeps their reservations (CustomerId becomes null).
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Customer)
                .WithMany(c => c.Reservations)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            // Deleting a reservation deletes its lines
            modelBuilder.Entity<CardReservation>()
                .HasOne(cr => cr.Reservation)
                .WithMany(r => r.CardReservations)
                .HasForeignKey(cr => cr.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);

            // A card that is in a reservation can't be deleted
            modelBuilder.Entity<CardReservation>()
                .HasOne(cr => cr.Card)
                .WithMany(c => c.CardReservations)
                .HasForeignKey(cr => cr.CardId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data: names, sets, numbers and rarities come from TCGdex (ExternalCardId = TCGdex card id).
            // Prices are approximate Cardmarket prices for that condition.
            modelBuilder.Entity<Card>().HasData(
                new Card { Id = 1, ExternalCardId = "sv03.5-199", Name = "Charizard ex", SetName = "151", CardNumber = "199/165", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 139.99m, Stock = 1 },
                new Card { Id = 2, ExternalCardId = "sv03-223", Name = "Charizard ex", SetName = "Obsidian Flames", CardNumber = "223/197", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 84.99m, Stock = 1 },
                new Card { Id = 3, ExternalCardId = "me02-125", Name = "Mega Charizard X ex", SetName = "Phantasmal Flames", CardNumber = "125/94", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 249.99m, Stock = 2 },
                new Card { Id = 4, ExternalCardId = "sv08-238", Name = "Pikachu ex", SetName = "Surging Sparks", CardNumber = "238/191", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 349.99m, Stock = 1 },
                new Card { Id = 5, ExternalCardId = "swsh4-188", Name = "Pikachu VMAX", SetName = "Vivid Voltage", CardNumber = "188/185", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 179.99m, Stock = 1 },
                new Card { Id = 6, ExternalCardId = "sv08.5-179", Name = "Pikachu ex", SetName = "Prismatic Evolutions", CardNumber = "179/131", Rarity = "Hyper rare", Condition = CardCondition.NearMint, Price = 99.99m, Stock = 2 },
                new Card { Id = 7, ExternalCardId = "swsh7-218", Name = "Rayquaza VMAX", SetName = "Evolving Skies", CardNumber = "218/203", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 599.99m, Stock = 1 },
                new Card { Id = 8, ExternalCardId = "swsh7-194", Name = "Rayquaza V", SetName = "Evolving Skies", CardNumber = "194/203", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 159.99m, Stock = 1 },
                new Card { Id = 9, ExternalCardId = "swsh12tg-TG29", Name = "Rayquaza VMAX", SetName = "Silver Tempest Trainer Gallery", CardNumber = "TG29/30", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 1 },
                new Card { Id = 10, ExternalCardId = "swsh7-215", Name = "Umbreon VMAX", SetName = "Evolving Skies", CardNumber = "215/203", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 1299.99m, Stock = 1 },
                new Card { Id = 11, ExternalCardId = "swsh7-215", Name = "Umbreon VMAX", SetName = "Evolving Skies", CardNumber = "215/203", Rarity = "Secret Rare", Condition = CardCondition.Mint, Price = 1429.99m, Stock = 1 },
                new Card { Id = 12, ExternalCardId = "swsh7-215", Name = "Umbreon VMAX", SetName = "Evolving Skies", CardNumber = "215/203", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 1104.99m, Stock = 1 },
                new Card { Id = 13, ExternalCardId = "swsh7-212", Name = "Sylveon VMAX", SetName = "Evolving Skies", CardNumber = "212/203", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 259.99m, Stock = 2 },
                new Card { Id = 14, ExternalCardId = "swsh7-212", Name = "Sylveon VMAX", SetName = "Evolving Skies", CardNumber = "212/203", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 219.99m, Stock = 1 },
                new Card { Id = 15, ExternalCardId = "swsh7-209", Name = "Glaceon VMAX", SetName = "Evolving Skies", CardNumber = "209/203", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 229.99m, Stock = 1 },
                new Card { Id = 16, ExternalCardId = "swsh7-209", Name = "Glaceon VMAX", SetName = "Evolving Skies", CardNumber = "209/203", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 194.99m, Stock = 1 },
                new Card { Id = 17, ExternalCardId = "swsh7-205", Name = "Leafeon VMAX", SetName = "Evolving Skies", CardNumber = "205/203", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 219.99m, Stock = 1 },
                new Card { Id = 18, ExternalCardId = "swsh7-205", Name = "Leafeon VMAX", SetName = "Evolving Skies", CardNumber = "205/203", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 184.99m, Stock = 1 },
                new Card { Id = 19, ExternalCardId = "swsh7-207", Name = "Gyarados VMAX", SetName = "Evolving Skies", CardNumber = "207/203", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 1 },
                new Card { Id = 20, ExternalCardId = "swsh7-189", Name = "Umbreon V", SetName = "Evolving Skies", CardNumber = "189/203", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 299.99m, Stock = 1 },
                new Card { Id = 21, ExternalCardId = "swsh7-189", Name = "Umbreon V", SetName = "Evolving Skies", CardNumber = "189/203", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 254.99m, Stock = 2 },
                new Card { Id = 22, ExternalCardId = "swsh7-192", Name = "Dragonite V", SetName = "Evolving Skies", CardNumber = "192/203", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 179.99m, Stock = 1 },
                new Card { Id = 23, ExternalCardId = "swsh7-192", Name = "Dragonite V", SetName = "Evolving Skies", CardNumber = "192/203", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 154.99m, Stock = 2 },
                new Card { Id = 24, ExternalCardId = "swsh7-184", Name = "Sylveon V", SetName = "Evolving Skies", CardNumber = "184/203", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 109.99m, Stock = 2 },
                new Card { Id = 25, ExternalCardId = "swsh7-184", Name = "Sylveon V", SetName = "Evolving Skies", CardNumber = "184/203", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 93.99m, Stock = 1 },
                new Card { Id = 26, ExternalCardId = "swsh7-180", Name = "Espeon V", SetName = "Evolving Skies", CardNumber = "180/203", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 89.99m, Stock = 2 },
                new Card { Id = 27, ExternalCardId = "swsh7-180", Name = "Espeon V", SetName = "Evolving Skies", CardNumber = "180/203", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 75.99m, Stock = 4 },
                new Card { Id = 28, ExternalCardId = "swsh7-175", Name = "Glaceon V", SetName = "Evolving Skies", CardNumber = "175/203", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 119.99m, Stock = 2 },
                new Card { Id = 29, ExternalCardId = "swsh7-175", Name = "Glaceon V", SetName = "Evolving Skies", CardNumber = "175/203", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 99.99m, Stock = 3 },
                new Card { Id = 30, ExternalCardId = "swsh7-167", Name = "Leafeon V", SetName = "Evolving Skies", CardNumber = "167/203", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 99.99m, Stock = 2 },
                new Card { Id = 31, ExternalCardId = "swsh7-167", Name = "Leafeon V", SetName = "Evolving Skies", CardNumber = "167/203", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 84.99m, Stock = 2 },
                new Card { Id = 32, ExternalCardId = "swsh7-196", Name = "Noivern V", SetName = "Evolving Skies", CardNumber = "196/203", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 44.99m, Stock = 3 },
                new Card { Id = 33, ExternalCardId = "swsh7-220", Name = "Duraludon VMAX", SetName = "Evolving Skies", CardNumber = "220/203", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 1 },
                new Card { Id = 34, ExternalCardId = "swsh8-269", Name = "Mew VMAX", SetName = "Fusion Strike", CardNumber = "269/264", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 179.99m, Stock = 1 },
                new Card { Id = 35, ExternalCardId = "swsh8-269", Name = "Mew VMAX", SetName = "Fusion Strike", CardNumber = "269/264", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 154.99m, Stock = 2 },
                new Card { Id = 36, ExternalCardId = "swsh8-270", Name = "Espeon VMAX", SetName = "Fusion Strike", CardNumber = "270/264", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 329.99m, Stock = 1 },
                new Card { Id = 37, ExternalCardId = "swsh8-270", Name = "Espeon VMAX", SetName = "Fusion Strike", CardNumber = "270/264", Rarity = "Secret Rare", Condition = CardCondition.Mint, Price = 364.99m, Stock = 2 },
                new Card { Id = 38, ExternalCardId = "swsh8-271", Name = "Gengar VMAX", SetName = "Fusion Strike", CardNumber = "271/264", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 399.99m, Stock = 2 },
                new Card { Id = 39, ExternalCardId = "swsh8-271", Name = "Gengar VMAX", SetName = "Fusion Strike", CardNumber = "271/264", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 339.99m, Stock = 2 },
                new Card { Id = 40, ExternalCardId = "swsh8-251", Name = "Mew V", SetName = "Fusion Strike", CardNumber = "251/264", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 1 },
                new Card { Id = 41, ExternalCardId = "swsh8-251", Name = "Mew V", SetName = "Fusion Strike", CardNumber = "251/264", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 4 },
                new Card { Id = 42, ExternalCardId = "swsh6-201", Name = "Blaziken VMAX", SetName = "Chilling Reign", CardNumber = "201/198", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 109.99m, Stock = 1 },
                new Card { Id = 43, ExternalCardId = "swsh6-201", Name = "Blaziken VMAX", SetName = "Chilling Reign", CardNumber = "201/198", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 93.99m, Stock = 4 },
                new Card { Id = 44, ExternalCardId = "swsh6-205", Name = "Shadow Rider Calyrex VMAX", SetName = "Chilling Reign", CardNumber = "205/198", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 79.99m, Stock = 1 },
                new Card { Id = 45, ExternalCardId = "swsh6-205", Name = "Shadow Rider Calyrex VMAX", SetName = "Chilling Reign", CardNumber = "205/198", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 67.99m, Stock = 3 },
                new Card { Id = 46, ExternalCardId = "swsh6-203", Name = "Ice Rider Calyrex VMAX", SetName = "Chilling Reign", CardNumber = "203/198", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 3 },
                new Card { Id = 47, ExternalCardId = "swsh6-203", Name = "Ice Rider Calyrex VMAX", SetName = "Chilling Reign", CardNumber = "203/198", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 2 },
                new Card { Id = 48, ExternalCardId = "swsh6-177", Name = "Galarian Moltres V", SetName = "Chilling Reign", CardNumber = "177/198", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 54.99m, Stock = 1 },
                new Card { Id = 49, ExternalCardId = "swsh6-174", Name = "Galarian Zapdos V", SetName = "Chilling Reign", CardNumber = "174/198", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 44.99m, Stock = 1 },
                new Card { Id = 50, ExternalCardId = "swsh6-172", Name = "Shadow Rider Calyrex V", SetName = "Chilling Reign", CardNumber = "172/198", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 2 },
                new Card { Id = 51, ExternalCardId = "swsh6-172", Name = "Shadow Rider Calyrex V", SetName = "Chilling Reign", CardNumber = "172/198", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 3 },
                new Card { Id = 52, ExternalCardId = "swsh6-168", Name = "Galarian Rapidash V", SetName = "Chilling Reign", CardNumber = "168/198", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 1 },
                new Card { Id = 53, ExternalCardId = "swsh6-183", Name = "Blissey V", SetName = "Chilling Reign", CardNumber = "183/198", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 2 },
                new Card { Id = 54, ExternalCardId = "swsh5-155", Name = "Tyranitar V", SetName = "Battle Styles", CardNumber = "155/163", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 119.99m, Stock = 1 },
                new Card { Id = 55, ExternalCardId = "swsh5-155", Name = "Tyranitar V", SetName = "Battle Styles", CardNumber = "155/163", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 99.99m, Stock = 4 },
                new Card { Id = 56, ExternalCardId = "swsh5-168", Name = "Single Strike Urshifu VMAX", SetName = "Battle Styles", CardNumber = "168/163", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 3 },
                new Card { Id = 57, ExternalCardId = "swsh5-168", Name = "Single Strike Urshifu VMAX", SetName = "Battle Styles", CardNumber = "168/163", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 4 },
                new Card { Id = 58, ExternalCardId = "swsh5-170", Name = "Rapid Strike Urshifu VMAX", SetName = "Battle Styles", CardNumber = "170/163", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 3 },
                new Card { Id = 59, ExternalCardId = "swsh5-170", Name = "Rapid Strike Urshifu VMAX", SetName = "Battle Styles", CardNumber = "170/163", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 2 },
                new Card { Id = 60, ExternalCardId = "swsh5-146", Name = "Empoleon V", SetName = "Battle Styles", CardNumber = "146/163", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 3 },
                new Card { Id = 61, ExternalCardId = "swsh5-146", Name = "Empoleon V", SetName = "Battle Styles", CardNumber = "146/163", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 3 },
                new Card { Id = 62, ExternalCardId = "swsh10-172", Name = "Machamp V", SetName = "Astral Radiance", CardNumber = "172/189", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 44.99m, Stock = 2 },
                new Card { Id = 63, ExternalCardId = "swsh11-186", Name = "Giratina V", SetName = "Lost Origin", CardNumber = "186/196", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 449.99m, Stock = 2 },
                new Card { Id = 64, ExternalCardId = "swsh11-186", Name = "Giratina V", SetName = "Lost Origin", CardNumber = "186/196", Rarity = "Ultra Rare", Condition = CardCondition.Mint, Price = 494.99m, Stock = 1 },
                new Card { Id = 65, ExternalCardId = "swsh11-186", Name = "Giratina V", SetName = "Lost Origin", CardNumber = "186/196", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 379.99m, Stock = 1 },
                new Card { Id = 66, ExternalCardId = "swsh11-212", Name = "Giratina VSTAR", SetName = "Lost Origin", CardNumber = "212/196", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 2 },
                new Card { Id = 67, ExternalCardId = "swsh11-212", Name = "Giratina VSTAR", SetName = "Lost Origin", CardNumber = "212/196", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 59.99m, Stock = 2 },
                new Card { Id = 68, ExternalCardId = "swsh11-180", Name = "Aerodactyl V", SetName = "Lost Origin", CardNumber = "180/196", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 4 },
                new Card { Id = 69, ExternalCardId = "swsh11-180", Name = "Aerodactyl V", SetName = "Lost Origin", CardNumber = "180/196", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 59.99m, Stock = 4 },
                new Card { Id = 70, ExternalCardId = "swsh12-186", Name = "Lugia V", SetName = "Silver Tempest", CardNumber = "186/195", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 299.99m, Stock = 2 },
                new Card { Id = 71, ExternalCardId = "swsh12-186", Name = "Lugia V", SetName = "Silver Tempest", CardNumber = "186/195", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 254.99m, Stock = 1 },
                new Card { Id = 72, ExternalCardId = "swsh12-211", Name = "Lugia VSTAR", SetName = "Silver Tempest", CardNumber = "211/195", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 3 },
                new Card { Id = 73, ExternalCardId = "swsh12-211", Name = "Lugia VSTAR", SetName = "Silver Tempest", CardNumber = "211/195", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 1 },
                new Card { Id = 74, ExternalCardId = "swsh12.5gg-GG69", Name = "Giratina VSTAR", SetName = "Crown Zenith Galarian Gallery", CardNumber = "GG69/70", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 179.99m, Stock = 1 },
                new Card { Id = 75, ExternalCardId = "swsh12.5gg-GG69", Name = "Giratina VSTAR", SetName = "Crown Zenith Galarian Gallery", CardNumber = "GG69/70", Rarity = "Secret Rare", Condition = CardCondition.Mint, Price = 199.99m, Stock = 1 },
                new Card { Id = 76, ExternalCardId = "swsh12.5gg-GG70", Name = "Arceus VSTAR", SetName = "Crown Zenith Galarian Gallery", CardNumber = "GG70/70", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 3 },
                new Card { Id = 77, ExternalCardId = "swsh12.5gg-GG70", Name = "Arceus VSTAR", SetName = "Crown Zenith Galarian Gallery", CardNumber = "GG70/70", Rarity = "Secret Rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 4 },
                new Card { Id = 78, ExternalCardId = "swsh12.5gg-GG44", Name = "Mewtwo VSTAR", SetName = "Crown Zenith Galarian Gallery", CardNumber = "GG44/70", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 54.99m, Stock = 3 },
                new Card { Id = 79, ExternalCardId = "swsh12.5gg-GG67", Name = "Origin Forme Palkia VSTAR", SetName = "Crown Zenith Galarian Gallery", CardNumber = "GG67/70", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 44.99m, Stock = 1 },
                new Card { Id = 80, ExternalCardId = "swsh9tg-TG23", Name = "Umbreon VMAX", SetName = "Brilliant Stars Trainer Gallery", CardNumber = "TG23/30", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 149.99m, Stock = 1 },
                new Card { Id = 81, ExternalCardId = "swsh9tg-TG23", Name = "Umbreon VMAX", SetName = "Brilliant Stars Trainer Gallery", CardNumber = "TG23/30", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 129.99m, Stock = 2 },
                new Card { Id = 82, ExternalCardId = "swsh9tg-TG22", Name = "Umbreon V", SetName = "Brilliant Stars Trainer Gallery", CardNumber = "TG22/30", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 2 },
                new Card { Id = 83, ExternalCardId = "swsh9tg-TG22", Name = "Umbreon V", SetName = "Brilliant Stars Trainer Gallery", CardNumber = "TG22/30", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 4 },
                new Card { Id = 84, ExternalCardId = "swsh9tg-TG15", Name = "Sylveon VMAX", SetName = "Brilliant Stars Trainer Gallery", CardNumber = "TG15/30", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 4 },
                new Card { Id = 85, ExternalCardId = "swsh9tg-TG15", Name = "Sylveon VMAX", SetName = "Brilliant Stars Trainer Gallery", CardNumber = "TG15/30", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 4 },
                new Card { Id = 86, ExternalCardId = "swsh11tg-TG30", Name = "Mew VMAX", SetName = "Lost Origin Trainer Gallery", CardNumber = "TG30/30", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 2 },
                new Card { Id = 87, ExternalCardId = "sma-SV69", Name = "Umbreon-GX", SetName = "Hidden Fates Shiny Vault", CardNumber = "SV69/94", Rarity = "Shiny rare", Condition = CardCondition.NearMint, Price = 119.99m, Stock = 2 },
                new Card { Id = 88, ExternalCardId = "sma-SV69", Name = "Umbreon-GX", SetName = "Hidden Fates Shiny Vault", CardNumber = "SV69/94", Rarity = "Shiny rare", Condition = CardCondition.Excellent, Price = 99.99m, Stock = 2 },
                new Card { Id = 89, ExternalCardId = "sma-SV59", Name = "Mewtwo-GX", SetName = "Hidden Fates Shiny Vault", CardNumber = "SV59/94", Rarity = "Shiny rare", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 2 },
                new Card { Id = 90, ExternalCardId = "sma-SV59", Name = "Mewtwo-GX", SetName = "Hidden Fates Shiny Vault", CardNumber = "SV59/94", Rarity = "Shiny rare", Condition = CardCondition.Excellent, Price = 59.99m, Stock = 3 },
                new Card { Id = 91, ExternalCardId = "sma-SV60", Name = "Espeon-GX", SetName = "Hidden Fates Shiny Vault", CardNumber = "SV60/94", Rarity = "Shiny rare", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 4 },
                new Card { Id = 92, ExternalCardId = "sma-SV60", Name = "Espeon-GX", SetName = "Hidden Fates Shiny Vault", CardNumber = "SV60/94", Rarity = "Shiny rare", Condition = CardCondition.Excellent, Price = 59.99m, Stock = 4 },
                new Card { Id = 93, ExternalCardId = "sma-SV76", Name = "Sylveon-GX", SetName = "Hidden Fates Shiny Vault", CardNumber = "SV76/94", Rarity = "Shiny rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 3 },
                new Card { Id = 94, ExternalCardId = "sma-SV76", Name = "Sylveon-GX", SetName = "Hidden Fates Shiny Vault", CardNumber = "SV76/94", Rarity = "Shiny rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 2 },
                new Card { Id = 95, ExternalCardId = "sma-SV56", Name = "Greninja-GX", SetName = "Hidden Fates Shiny Vault", CardNumber = "SV56/94", Rarity = "Shiny rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 2 },
                new Card { Id = 96, ExternalCardId = "swsh4.5sv-SV119", Name = "Ditto VMAX", SetName = "Shining Fates Shiny Vault", CardNumber = "SV119/122", Rarity = "Shiny rare VMAX", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 4 },
                new Card { Id = 97, ExternalCardId = "swsh4.5sv-SV119", Name = "Ditto VMAX", SetName = "Shining Fates Shiny Vault", CardNumber = "SV119/122", Rarity = "Shiny rare VMAX", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 1 },
                new Card { Id = 98, ExternalCardId = "cel25cc-CC015", Name = "Umbreon ☆", SetName = "Celebrations Classic Collection", CardNumber = "CC015/25", Rarity = "Classic Collection", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 1 },
                new Card { Id = 99, ExternalCardId = "cel25cc-CC015", Name = "Umbreon ☆", SetName = "Celebrations Classic Collection", CardNumber = "CC015/25", Rarity = "Classic Collection", Condition = CardCondition.Excellent, Price = 59.99m, Stock = 1 },
                new Card { Id = 100, ExternalCardId = "sm9-170", Name = "Latias & Latios GX", SetName = "Team Up", CardNumber = "170/181", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 249.99m, Stock = 1 },
                new Card { Id = 101, ExternalCardId = "sm9-170", Name = "Latias & Latios GX", SetName = "Team Up", CardNumber = "170/181", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 209.99m, Stock = 1 },
                new Card { Id = 102, ExternalCardId = "sm9-165", Name = "Gengar & Mimikyu GX", SetName = "Team Up", CardNumber = "165/181", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 149.99m, Stock = 2 },
                new Card { Id = 103, ExternalCardId = "sm9-165", Name = "Gengar & Mimikyu GX", SetName = "Team Up", CardNumber = "165/181", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 129.99m, Stock = 1 },
                new Card { Id = 104, ExternalCardId = "sm11-222", Name = "Mewtwo & Mew GX", SetName = "Unified Minds", CardNumber = "222/236", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 149.99m, Stock = 2 },
                new Card { Id = 105, ExternalCardId = "sm11-222", Name = "Mewtwo & Mew GX", SetName = "Unified Minds", CardNumber = "222/236", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 129.99m, Stock = 2 },
                new Card { Id = 106, ExternalCardId = "sm11-226", Name = "Mega Sableye & Tyranitar GX", SetName = "Unified Minds", CardNumber = "226/236", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 99.99m, Stock = 4 },
                new Card { Id = 107, ExternalCardId = "sm11-226", Name = "Mega Sableye & Tyranitar GX", SetName = "Unified Minds", CardNumber = "226/236", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 84.99m, Stock = 3 },
                new Card { Id = 108, ExternalCardId = "sm11-221", Name = "Raichu & Alolan Raichu GX", SetName = "Unified Minds", CardNumber = "221/236", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 1 },
                new Card { Id = 109, ExternalCardId = "sm11-221", Name = "Raichu & Alolan Raichu GX", SetName = "Unified Minds", CardNumber = "221/236", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 59.99m, Stock = 1 },
                new Card { Id = 110, ExternalCardId = "sm12-221", Name = "Arceus & Dialga & Palkia GX", SetName = "Cosmic Eclipse", CardNumber = "221/236", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 179.99m, Stock = 2 },
                new Card { Id = 111, ExternalCardId = "sm12-221", Name = "Arceus & Dialga & Palkia GX", SetName = "Cosmic Eclipse", CardNumber = "221/236", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 154.99m, Stock = 2 },
                new Card { Id = 112, ExternalCardId = "sm12-226", Name = "Mega Lopunny & Jigglypuff GX", SetName = "Cosmic Eclipse", CardNumber = "226/236", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 119.99m, Stock = 1 },
                new Card { Id = 113, ExternalCardId = "sm12-226", Name = "Mega Lopunny & Jigglypuff GX", SetName = "Cosmic Eclipse", CardNumber = "226/236", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 99.99m, Stock = 3 },
                new Card { Id = 114, ExternalCardId = "sm12-215", Name = "Blastoise & Piplup GX", SetName = "Cosmic Eclipse", CardNumber = "215/236", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 4 },
                new Card { Id = 115, ExternalCardId = "sm12-215", Name = "Blastoise & Piplup GX", SetName = "Cosmic Eclipse", CardNumber = "215/236", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 2 },
                new Card { Id = 116, ExternalCardId = "sm10-205", Name = "Gardevoir & Sylveon GX", SetName = "Unbroken Bonds", CardNumber = "205/214", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 119.99m, Stock = 2 },
                new Card { Id = 117, ExternalCardId = "sm10-205", Name = "Gardevoir & Sylveon GX", SetName = "Unbroken Bonds", CardNumber = "205/214", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 99.99m, Stock = 1 },
                new Card { Id = 118, ExternalCardId = "sm10-201", Name = "Greninja & Zoroark GX", SetName = "Unbroken Bonds", CardNumber = "201/214", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 79.99m, Stock = 3 },
                new Card { Id = 119, ExternalCardId = "sm10-201", Name = "Greninja & Zoroark GX", SetName = "Unbroken Bonds", CardNumber = "201/214", Rarity = "Ultra Rare", Condition = CardCondition.Excellent, Price = 67.99m, Stock = 2 },
                new Card { Id = 120, ExternalCardId = "sv01-245", Name = "Gardevoir ex", SetName = "Scarlet & Violet", CardNumber = "245/198", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 44.99m, Stock = 1 },
                new Card { Id = 121, ExternalCardId = "sv02-269", Name = "Iono", SetName = "Paldea Evolved", CardNumber = "269/193", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 3 },
                new Card { Id = 122, ExternalCardId = "sv02-269", Name = "Iono", SetName = "Paldea Evolved", CardNumber = "269/193", Rarity = "Special illustration rare", Condition = CardCondition.Mint, Price = 76.99m, Stock = 2 },
                new Card { Id = 123, ExternalCardId = "sv02-203", Name = "Magikarp", SetName = "Paldea Evolved", CardNumber = "203/193", Rarity = "Illustration rare", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 2 },
                new Card { Id = 124, ExternalCardId = "sv02-203", Name = "Magikarp", SetName = "Paldea Evolved", CardNumber = "203/193", Rarity = "Illustration rare", Condition = CardCondition.Excellent, Price = 59.99m, Stock = 3 },
                new Card { Id = 125, ExternalCardId = "sv03.5-198", Name = "Venusaur ex", SetName = "151", CardNumber = "198/165", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 2 },
                new Card { Id = 126, ExternalCardId = "sv03.5-198", Name = "Venusaur ex", SetName = "151", CardNumber = "198/165", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 59.99m, Stock = 1 },
                new Card { Id = 127, ExternalCardId = "sv03.5-200", Name = "Blastoise ex", SetName = "151", CardNumber = "200/165", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 74.99m, Stock = 3 },
                new Card { Id = 128, ExternalCardId = "sv03.5-200", Name = "Blastoise ex", SetName = "151", CardNumber = "200/165", Rarity = "Special illustration rare", Condition = CardCondition.Mint, Price = 81.99m, Stock = 4 },
                new Card { Id = 129, ExternalCardId = "sv03.5-201", Name = "Alakazam ex", SetName = "151", CardNumber = "201/165", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 44.99m, Stock = 1 },
                new Card { Id = 130, ExternalCardId = "sv03.5-203", Name = "Erika's Invitation", SetName = "151", CardNumber = "203/165", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 1 },
                new Card { Id = 131, ExternalCardId = "sv03.5-203", Name = "Erika's Invitation", SetName = "151", CardNumber = "203/165", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 59.99m, Stock = 3 },
                new Card { Id = 132, ExternalCardId = "sv03.5-205", Name = "Mew ex", SetName = "151", CardNumber = "205/165", Rarity = "Hyper rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 3 },
                new Card { Id = 133, ExternalCardId = "sv04-251", Name = "Roaring Moon ex", SetName = "Paradox Rift", CardNumber = "251/182", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 2 },
                new Card { Id = 134, ExternalCardId = "sv04-245", Name = "Garchomp ex", SetName = "Paradox Rift", CardNumber = "245/182", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 39.99m, Stock = 1 },
                new Card { Id = 135, ExternalCardId = "sv04.5-232", Name = "Mew ex", SetName = "Paldean Fates", CardNumber = "232/91", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 2 },
                new Card { Id = 136, ExternalCardId = "sv04.5-232", Name = "Mew ex", SetName = "Paldean Fates", CardNumber = "232/91", Rarity = "Special illustration rare", Condition = CardCondition.Mint, Price = 76.99m, Stock = 1 },
                new Card { Id = 137, ExternalCardId = "sv05-205", Name = "Walking Wake ex", SetName = "Temporal Forces", CardNumber = "205/162", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 39.99m, Stock = 1 },
                new Card { Id = 138, ExternalCardId = "sv06-214", Name = "Greninja ex", SetName = "Twilight Masquerade", CardNumber = "214/167", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 159.99m, Stock = 2 },
                new Card { Id = 139, ExternalCardId = "sv06-214", Name = "Greninja ex", SetName = "Twilight Masquerade", CardNumber = "214/167", Rarity = "Special illustration rare", Condition = CardCondition.Mint, Price = 174.99m, Stock = 1 },
                new Card { Id = 140, ExternalCardId = "sv06-214", Name = "Greninja ex", SetName = "Twilight Masquerade", CardNumber = "214/167", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 134.99m, Stock = 1 },
                new Card { Id = 141, ExternalCardId = "sv07-170", Name = "Terapagos ex", SetName = "Stellar Crown", CardNumber = "170/142", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 2 },
                new Card { Id = 142, ExternalCardId = "sv07-172", Name = "Lacey", SetName = "Stellar Crown", CardNumber = "172/142", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 4 },
                new Card { Id = 143, ExternalCardId = "sv08-239", Name = "Latias ex", SetName = "Surging Sparks", CardNumber = "239/191", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 119.99m, Stock = 1 },
                new Card { Id = 144, ExternalCardId = "sv08-239", Name = "Latias ex", SetName = "Surging Sparks", CardNumber = "239/191", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 99.99m, Stock = 3 },
                new Card { Id = 145, ExternalCardId = "sv08-237", Name = "Milotic ex", SetName = "Surging Sparks", CardNumber = "237/191", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 4 },
                new Card { Id = 146, ExternalCardId = "sv08-237", Name = "Milotic ex", SetName = "Surging Sparks", CardNumber = "237/191", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 50.99m, Stock = 2 },
                new Card { Id = 147, ExternalCardId = "sv08.5-161", Name = "Umbreon ex", SetName = "Prismatic Evolutions", CardNumber = "161/131", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 1099.99m, Stock = 1 },
                new Card { Id = 148, ExternalCardId = "sv08.5-161", Name = "Umbreon ex", SetName = "Prismatic Evolutions", CardNumber = "161/131", Rarity = "Special illustration rare", Condition = CardCondition.Mint, Price = 1209.99m, Stock = 1 },
                new Card { Id = 149, ExternalCardId = "sv08.5-161", Name = "Umbreon ex", SetName = "Prismatic Evolutions", CardNumber = "161/131", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 934.99m, Stock = 1 },
                new Card { Id = 150, ExternalCardId = "sv08.5-156", Name = "Sylveon ex", SetName = "Prismatic Evolutions", CardNumber = "156/131", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 299.99m, Stock = 1 },
                new Card { Id = 151, ExternalCardId = "sv08.5-156", Name = "Sylveon ex", SetName = "Prismatic Evolutions", CardNumber = "156/131", Rarity = "Special illustration rare", Condition = CardCondition.Mint, Price = 329.99m, Stock = 2 },
                new Card { Id = 152, ExternalCardId = "sv08.5-156", Name = "Sylveon ex", SetName = "Prismatic Evolutions", CardNumber = "156/131", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 254.99m, Stock = 2 },
                new Card { Id = 153, ExternalCardId = "sv08.5-155", Name = "Espeon ex", SetName = "Prismatic Evolutions", CardNumber = "155/131", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 299.99m, Stock = 2 },
                new Card { Id = 154, ExternalCardId = "sv08.5-155", Name = "Espeon ex", SetName = "Prismatic Evolutions", CardNumber = "155/131", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 254.99m, Stock = 2 },
                new Card { Id = 155, ExternalCardId = "sv08.5-167", Name = "Eevee ex", SetName = "Prismatic Evolutions", CardNumber = "167/131", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 149.99m, Stock = 2 },
                new Card { Id = 156, ExternalCardId = "sv08.5-167", Name = "Eevee ex", SetName = "Prismatic Evolutions", CardNumber = "167/131", Rarity = "Special illustration rare", Condition = CardCondition.Mint, Price = 164.99m, Stock = 1 },
                new Card { Id = 157, ExternalCardId = "sv08.5-150", Name = "Glaceon ex", SetName = "Prismatic Evolutions", CardNumber = "150/131", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 179.99m, Stock = 1 },
                new Card { Id = 158, ExternalCardId = "sv08.5-150", Name = "Glaceon ex", SetName = "Prismatic Evolutions", CardNumber = "150/131", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 154.99m, Stock = 1 },
                new Card { Id = 159, ExternalCardId = "sv08.5-149", Name = "Vaporeon ex", SetName = "Prismatic Evolutions", CardNumber = "149/131", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 159.99m, Stock = 1 },
                new Card { Id = 160, ExternalCardId = "sv08.5-149", Name = "Vaporeon ex", SetName = "Prismatic Evolutions", CardNumber = "149/131", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 134.99m, Stock = 2 },
                new Card { Id = 161, ExternalCardId = "sv08.5-153", Name = "Jolteon ex", SetName = "Prismatic Evolutions", CardNumber = "153/131", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 149.99m, Stock = 1 },
                new Card { Id = 162, ExternalCardId = "sv08.5-153", Name = "Jolteon ex", SetName = "Prismatic Evolutions", CardNumber = "153/131", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 129.99m, Stock = 1 },
                new Card { Id = 163, ExternalCardId = "sv08.5-146", Name = "Flareon ex", SetName = "Prismatic Evolutions", CardNumber = "146/131", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 139.99m, Stock = 1 },
                new Card { Id = 164, ExternalCardId = "sv08.5-146", Name = "Flareon ex", SetName = "Prismatic Evolutions", CardNumber = "146/131", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 119.99m, Stock = 1 },
                new Card { Id = 165, ExternalCardId = "sv08.5-144", Name = "Leafeon ex", SetName = "Prismatic Evolutions", CardNumber = "144/131", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 159.99m, Stock = 1 },
                new Card { Id = 166, ExternalCardId = "sv08.5-144", Name = "Leafeon ex", SetName = "Prismatic Evolutions", CardNumber = "144/131", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 134.99m, Stock = 1 },
                new Card { Id = 167, ExternalCardId = "sv08.5-165", Name = "Dragapult ex", SetName = "Prismatic Evolutions", CardNumber = "165/131", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 2 },
                new Card { Id = 168, ExternalCardId = "sv08.5-169", Name = "Terapagos ex", SetName = "Prismatic Evolutions", CardNumber = "169/131", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 1 },
                new Card { Id = 169, ExternalCardId = "sv09-184", Name = "Lillie's Clefairy ex", SetName = "Journey Together", CardNumber = "184/159", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 89.99m, Stock = 1 },
                new Card { Id = 170, ExternalCardId = "sv09-184", Name = "Lillie's Clefairy ex", SetName = "Journey Together", CardNumber = "184/159", Rarity = "Special illustration rare", Condition = CardCondition.Mint, Price = 98.99m, Stock = 3 },
                new Card { Id = 171, ExternalCardId = "sv09-185", Name = "N's Zoroark ex", SetName = "Journey Together", CardNumber = "185/159", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 79.99m, Stock = 1 },
                new Card { Id = 172, ExternalCardId = "sv09-185", Name = "N's Zoroark ex", SetName = "Journey Together", CardNumber = "185/159", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 67.99m, Stock = 2 },
                new Card { Id = 173, ExternalCardId = "sv09-186", Name = "Hop's Zacian ex", SetName = "Journey Together", CardNumber = "186/159", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 3 },
                new Card { Id = 174, ExternalCardId = "sv09-187", Name = "Salamence ex", SetName = "Journey Together", CardNumber = "187/159", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 44.99m, Stock = 4 },
                new Card { Id = 175, ExternalCardId = "sv10-231", Name = "Team Rocket's Mewtwo ex", SetName = "Destined Rivals", CardNumber = "231/182", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 149.99m, Stock = 1 },
                new Card { Id = 176, ExternalCardId = "sv10-231", Name = "Team Rocket's Mewtwo ex", SetName = "Destined Rivals", CardNumber = "231/182", Rarity = "Special illustration rare", Condition = CardCondition.Mint, Price = 164.99m, Stock = 1 },
                new Card { Id = 177, ExternalCardId = "sv10-231", Name = "Team Rocket's Mewtwo ex", SetName = "Destined Rivals", CardNumber = "231/182", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 129.99m, Stock = 2 },
                new Card { Id = 178, ExternalCardId = "sv10-230", Name = "Ethan's Ho-Oh ex", SetName = "Destined Rivals", CardNumber = "230/182", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 119.99m, Stock = 1 },
                new Card { Id = 179, ExternalCardId = "sv10-230", Name = "Ethan's Ho-Oh ex", SetName = "Destined Rivals", CardNumber = "230/182", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 99.99m, Stock = 4 },
                new Card { Id = 180, ExternalCardId = "sv10-232", Name = "Cynthia's Garchomp ex", SetName = "Destined Rivals", CardNumber = "232/182", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 79.99m, Stock = 4 },
                new Card { Id = 181, ExternalCardId = "sv10-232", Name = "Cynthia's Garchomp ex", SetName = "Destined Rivals", CardNumber = "232/182", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 67.99m, Stock = 2 },
                new Card { Id = 182, ExternalCardId = "sv10-229", Name = "Team Rocket's Moltres ex", SetName = "Destined Rivals", CardNumber = "229/182", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 1 },
                new Card { Id = 183, ExternalCardId = "sv10.5b-166", Name = "Zekrom ex", SetName = "Black Bolt", CardNumber = "166/86", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 89.99m, Stock = 1 },
                new Card { Id = 184, ExternalCardId = "sv10.5b-166", Name = "Zekrom ex", SetName = "Black Bolt", CardNumber = "166/86", Rarity = "Special illustration rare", Condition = CardCondition.Mint, Price = 98.99m, Stock = 4 },
                new Card { Id = 185, ExternalCardId = "sv10.5w-166", Name = "Reshiram ex", SetName = "White Flare", CardNumber = "166/86", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 79.99m, Stock = 3 },
                new Card { Id = 186, ExternalCardId = "sv10.5w-166", Name = "Reshiram ex", SetName = "White Flare", CardNumber = "166/86", Rarity = "Special illustration rare", Condition = CardCondition.Mint, Price = 87.99m, Stock = 4 },
                new Card { Id = 187, ExternalCardId = "sv10.5w-171", Name = "Hilda", SetName = "White Flare", CardNumber = "171/86", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 4 },
                new Card { Id = 188, ExternalCardId = "sv10.5w-171", Name = "Hilda", SetName = "White Flare", CardNumber = "171/86", Rarity = "Special illustration rare", Condition = CardCondition.Excellent, Price = 59.99m, Stock = 4 },
                new Card { Id = 189, ExternalCardId = "me01-178", Name = "Mega Gardevoir ex", SetName = "Mega Evolution", CardNumber = "178/132", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 79.99m, Stock = 1 },
                new Card { Id = 190, ExternalCardId = "me01-178", Name = "Mega Gardevoir ex", SetName = "Mega Evolution", CardNumber = "178/132", Rarity = "Special illustration rare", Condition = CardCondition.Mint, Price = 87.99m, Stock = 1 },
                new Card { Id = 191, ExternalCardId = "me01-179", Name = "Mega Lucario ex", SetName = "Mega Evolution", CardNumber = "179/132", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 69.99m, Stock = 1 },
                new Card { Id = 192, ExternalCardId = "me01-184", Name = "Lillie's Determination", SetName = "Mega Evolution", CardNumber = "184/132", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 4 },
                new Card { Id = 193, ExternalCardId = "me02-129", Name = "Dawn", SetName = "Phantasmal Flames", CardNumber = "129/94", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 3 },
                new Card { Id = 194, ExternalCardId = "sm9-161", Name = "Magikarp & Wailord GX", SetName = "Team Up", CardNumber = "161/181", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 149.99m, Stock = 1 },
                new Card { Id = 195, ExternalCardId = "sm10-192", Name = "Pheromosa & Buzzwole GX", SetName = "Unbroken Bonds", CardNumber = "192/214", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 2 },
                new Card { Id = 196, ExternalCardId = "sm10-199", Name = "Marshadow & Machamp GX", SetName = "Unbroken Bonds", CardNumber = "199/214", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 2 },
                new Card { Id = 197, ExternalCardId = "sm11-218", Name = "Slowpoke & Psyduck GX", SetName = "Unified Minds", CardNumber = "218/236", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 2 },
                new Card { Id = 198, ExternalCardId = "me01-181", Name = "Mega Latias ex", SetName = "Mega Evolution", CardNumber = "181/132", Rarity = "Special illustration rare", Condition = CardCondition.NearMint, Price = 59.99m, Stock = 4 },
                new Card { Id = 199, ExternalCardId = "swsh5-153", Name = "Rapid Strike Urshifu V", SetName = "Battle Styles", CardNumber = "153/163", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 2 },
                new Card { Id = 200, ExternalCardId = "swsh5-151", Name = "Single Strike Urshifu V", SetName = "Battle Styles", CardNumber = "151/163", Rarity = "Ultra Rare", Condition = CardCondition.NearMint, Price = 49.99m, Stock = 4 },
                new Card { Id = 201, ExternalCardId = "xy7-98", Name = "M Rayquaza EX", SetName = "Ancient Origins", CardNumber = "98/98", Rarity = "Secret Rare", Condition = CardCondition.NearMint, Price = 74.99m, Stock = 1 }
            );
        }
    }
}

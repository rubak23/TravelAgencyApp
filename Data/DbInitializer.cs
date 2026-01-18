using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Models;

namespace TravelAgencyApp.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext db)
        {
            db.Database.Migrate();
            if (!db.BookingRules.Any())
            {
                db.BookingRules.Add(new BookingRule
                {
                    Id = 1,
                    LatestBookingDaysBeforeStart = 0,
                    CancellationAllowedDaysBeforeStart = 0,
                    ReminderDaysBeforeStart = 5
                });
                db.SaveChanges();
            }


            // =========================
            // 1) Seed Cities
            // =========================
            var cities = new List<City>
            {
                // Beach
                NewCity("Miami", "USA", "Beach", "/images/trips/Miami%20Beach.jpg",
                    "White sands, turquoise water, and endless sunshine."),
                NewCity("Honolulu", "USA", "Beach", "/images/trips/Hawaii%20Sunshine.jpg",
                    "Volcano views, surf vibes, and tropical escapes."),
                NewCity("Barcelona", "Spain", "Beach", "/images/trips/Barcelona%20Beach.jpg",
                    "City energy + sea breeze + golden beaches."),
                NewCity("Phuket", "Thailand", "Beach", "/images/trips/Phuket%20Paradise.jpg",
                    "Island paradise with sunsets and crystal-clear water."),
                NewCity("Maldives", "Maldives", "Beach", "/images/trips/Maldives%20All%20Inclusive.jpg",
                    "Overwater dreams, calm lagoons, pure luxury."),
                NewCity("Cancun", "Mexico", "Beach", "/images/trips/Cancun%20All%20Inclusive.jpg",
                    "Caribbean vibes, white beaches, and vibrant nightlife."),
                NewCity("Malaga", "Spain", "Beach", "/images/trips/Malaga%20Coast.jpg",
                    "Costa del Sol beaches and Mediterranean charm."),

                // Romantic
                NewCity("Paris", "France", "Romantic", "/images/trips/Paris%20Weekend.jpg",
                    "A classic romance—cafés, art, and Eiffel nights."),
                NewCity("Venice", "Italy", "Romantic", "/images/trips/Venice%20Romance.jpg",
                    "Gondolas, canals, and dreamy sunsets."),
                NewCity("Santorini", "Greece", "Romantic", "/images/trips/Santorini%20Escape.jpg",
                    "Blue domes, sunset views, and Greek island charm."),
                NewCity("Vienna", "Austria", "Romantic", "/images/trips/Vienna%20Classic.jpg",
                    "Classical music, palaces, and Viennese coffee."),

                // Family
                NewCity("Rome", "Italy", "Family", "/images/trips/Rome%20City%20Break.jpg",
                    "History, food, and family-friendly adventures."),
                NewCity("London", "UK", "Family", "/images/trips/London%20City%20Trip.jpg",
                    "Museums, parks, and iconic attractions for all ages."),
                NewCity("Tokyo", "Japan", "Family", "/images/trips/Tokyo%20Explorer.jpg",
                    "Anime, tech, temples, and unique experiences."),
                NewCity("New York", "USA", "Family", "/images/trips/New%20York%20Lights.jpg",
                    "Times Square, Statue of Liberty, Broadway shows."),

                // Cheap
                NewCity("Prague", "Czech Republic", "Cheap", "/images/trips/Prague%20Old%20Town.jpg",
                    "Old town charm with budget-friendly fun."),
                NewCity("Athens", "Greece", "Cheap", "/images/trips/Athens%20Quick%20Escape.jpg",
                    "History + great food on a friendly budget."),
                NewCity("Bangkok", "Thailand", "Cheap", "/images/trips/Bangkok%20&%20Temples.jpg",
                    "Street food, temples, and low-cost adventures."),
                NewCity("Toronto", "Canada", "Cheap", "/images/trips/Toronto%20City.jpg",
                    "CN Tower, Niagara Falls, multicultural city."),

                // Adventure
                NewCity("Sydney", "Australia", "Adventure", "/images/trips/Sydney%20Adventure.jpg",
                    "Outdoor thrills, coast walks, and epic views."),
                NewCity("Cape Town", "South Africa", "Adventure", "/images/trips/Cape%20Town%20Nature.jpg",
                    "Mountains, oceans, and wild nature experiences."),

                // Luxury
                NewCity("Dubai", "UAE", "Luxury", "/images/trips/Dubai%20Luxury.jpg",
                    "Luxury hotels, shopping, and skyline nights."),

                // LastMinute
                NewCity("Berlin", "Germany", "LastMinute", "/images/trips/Berlin%20History.jpg",
                    "Culture, history, spontaneous city breaks."),
                NewCity("Istanbul", "Turkey", "LastMinute", "/images/trips/Istanbul%20Weekend.jpg",
                    "Hagia Sophia, Grand Bazaar, Bosphorus cruises."),

                // AllInclusive
                NewCity("Sharm El Sheikh", "Egypt", "AllInclusive", "/images/trips/Sharm%20All%20Inclusive.jpg",
                    "Red Sea diving, all-inclusive resorts, relaxation."),
                NewCity("Bali", "Indonesia", "AllInclusive", "/images/trips/Bali%20Retreat.jpg",
                    "Temples, rice terraces, spa resorts, tropical paradise."),
            };

            foreach (var c in cities)
            {
                var existing = db.Cities.FirstOrDefault(x => x.Name == c.Name);
                if (existing == null)
                {
                    db.Cities.Add(c);
                }
                else
                {
                    existing.Country = c.Country;
                    existing.Category = c.Category;
                    existing.ImageUrl = c.ImageUrl;
                    existing.ShortDescription = c.ShortDescription;
                }
            }

            db.SaveChanges();

            City GetCity(string name) => db.Cities.First(x => x.Name == name);

            // =========================
            // 2) Seed Hotels
            // =========================
            var hotels = new List<Hotel>
            {
                NewHotel(GetCity("Miami").Id, "B Ocean Resort", 4, 210, 12, "/images/trips/Miami%20Beach.jpg",
                    "Fort Lauderdale Beach", "Beachfront stay with pool, modern rooms."),
                NewHotel(GetCity("Miami").Id, "South Beach Suites", 3, 140, 8, "/images/trips/Miami%20Beach.jpg",
                    "South Beach", "Affordable comfort near cafés and nightlife."),
                NewHotel(GetCity("Honolulu").Id, "Waikiki Ocean View", 4, 260, 10, "/images/trips/Hawaii%20Sunshine.jpg",
                    "Waikiki", "Ocean views and steps from Waikiki Beach."),
                NewHotel(GetCity("Barcelona").Id, "Barcelona Sea Hotel", 4, 220, 9, "/images/trips/Barcelona%20Beach.jpg",
                    "Barceloneta", "Walk to the beach, modern rooms."),
                NewHotel(GetCity("Phuket").Id, "Phuket Sunset Resort", 4, 180, 11, "/images/trips/Phuket%20Paradise.jpg",
                    "Patong", "Sunset views, pool, beach access."),
                NewHotel(GetCity("Maldives").Id, "Maldives Lagoon Villas", 5, 520, 6, "/images/trips/Maldives%20All%20Inclusive.jpg",
                    "Lagoon", "Overwater villas, premium service."),
                NewHotel(GetCity("Paris").Id, "Eiffel Boutique Hotel", 5, 320, 6, "/images/trips/Paris%20Weekend.jpg",
                    "Near Eiffel Tower", "Luxury boutique stay with romantic suites."),
                NewHotel(GetCity("Rome").Id, "Colosseum Family Inn", 4, 190, 14, "/images/trips/Rome%20City%20Break.jpg",
                    "Central Rome", "Family rooms, close to landmarks."),
                NewHotel(GetCity("Dubai").Id, "Burj Al Arab View Hotel", 5, 450, 8, "/images/trips/Dubai%20Luxury.jpg",
                    "Jumeirah Beach", "Luxury beachfront with Burj Al Arab views."),
                NewHotel(GetCity("Sharm El Sheikh").Id, "Red Sea Resort", 5, 280, 20, "/images/trips/Sharm%20All%20Inclusive.jpg",
                    "Naama Bay", "All-inclusive with diving center."),
            };

            foreach (var h in hotels)
            {
                var existing = db.Hotels.FirstOrDefault(x => x.Name == h.Name);
                if (existing == null)
                {
                    db.Hotels.Add(h);
                }
                else
                {
                    existing.CityId = h.CityId;
                    existing.Stars = h.Stars;
                    existing.PricePerNight = h.PricePerNight;
                    existing.AvailableRooms = h.AvailableRooms;
                    existing.ImageUrl = h.ImageUrl;
                    existing.LocationText = h.LocationText;
                    existing.Description = h.Description;
                }
            }

            db.SaveChanges();

            // =========================
            // 3) Seed 26 Trips
            // =========================
            if (!db.TripPackages.Any())
            {
                var trips = new List<TripPackage>
                {
                    // Beach (6)
                    NewTrip("Miami Beach Escape", "USA", "Miami", "Beach", "Family",
                        new DateTime(2026, 3, 15), new DateTime(2026, 3, 22), 7, 1499, 1799, null, null, 10, 0,
                        "Sunny Miami beaches with family activities.", "/images/trips/Miami%20Beach.jpg", GetCity("Miami").Id),

                    NewTrip("Hawaii Sunshine Package", "USA", "Honolulu", "Beach", "Honeymoon",
                        new DateTime(2026, 4, 10), new DateTime(2026, 4, 18), 8, 2299, null, null, null, 8, 18,
                        "Romantic Hawaiian getaway with volcano tours.", "/images/trips/Hawaii%20Sunshine.jpg", GetCity("Honolulu").Id),

                    NewTrip("Barcelona Beach & City", "Spain", "Barcelona", "Beach", "Family",
                        new DateTime(2026, 5, 5), new DateTime(2026, 5, 12), 7, 1699, null, null, null, 12, 0,
                        "Beach relaxation with Gaudi architecture.", "/images/trips/Barcelona%20Beach.jpg", GetCity("Barcelona").Id),

                    NewTrip("Phuket Paradise", "Thailand", "Phuket", "Beach", "Adventure",
                        new DateTime(2026, 6, 1), new DateTime(2026, 6, 9), 8, 1399, 1599, 1299, DateTime.Today.AddDays(5), 15, 0,
                        "Island hopping, snorkeling, Thai cuisine.", "/images/trips/Phuket%20Paradise.jpg", GetCity("Phuket").Id),

                    NewTrip("Maldives All Inclusive", "Maldives", "Maldives", "Beach", "Luxury",
                        new DateTime(2026, 7, 15), new DateTime(2026, 7, 22), 7, 4999, null, null, null, 5, 21,
                        "Overwater bungalows, diving, luxury.", "/images/trips/Maldives%20All%20Inclusive.jpg", GetCity("Maldives").Id),

                    NewTrip("Cancun All Inclusive", "Mexico", "Cancun", "Beach", "Family",
                        new DateTime(2026, 8, 10), new DateTime(2026, 8, 17), 7, 1899, null, null, null, 18, 0,
                        "Caribbean beaches with Mayan ruins.", "/images/trips/Cancun%20All%20Inclusive.jpg", GetCity("Cancun").Id),

                    // Romantic (4)
                    NewTrip("Paris Weekend Romance", "France", "Paris", "Romantic", "Honeymoon",
                        new DateTime(2026, 2, 14), new DateTime(2026, 2, 17), 3, 999, null, null, null, 10, 18,
                        "Valentine's: Eiffel Tower, Louvre, Seine cruise.", "/images/trips/Paris%20Weekend.jpg", GetCity("Paris").Id),

                    NewTrip("Venice Gondola Dreams", "Italy", "Venice", "Romantic", "Honeymoon",
                        new DateTime(2026, 3, 20), new DateTime(2026, 3, 24), 4, 1299, 1499, 1199, DateTime.Today.AddDays(3), 8, 18,
                        "Gondola rides, St. Mark's Square.", "/images/trips/Venice%20Romance.jpg", GetCity("Venice").Id),

                    NewTrip("Santorini Sunset Escape", "Greece", "Santorini", "Romantic", "Honeymoon",
                        new DateTime(2026, 9, 10), new DateTime(2026, 9, 16), 6, 2199, null, null, null, 6, 18,
                        "Blue domes, caldera views, wine tasting.", "/images/trips/Santorini%20Escape.jpg", GetCity("Santorini").Id),

                    NewTrip("Vienna Classic", "Austria", "Vienna", "Romantic", "Honeymoon",
                        new DateTime(2026, 8, 20), new DateTime(2026, 8, 25), 5, 1599, null, null, null, 8, 18,
                        "Schönbrunn Palace, opera, coffee houses.", "/images/trips/Vienna%20Classic.jpg", GetCity("Vienna").Id),

                    // Family (4)
                    NewTrip("Rome City Break", "Italy", "Rome", "Family", "Family",
                        new DateTime(2026, 4, 1), new DateTime(2026, 4, 7), 6, 1599, null, null, null, 15, 0,
                        "Colosseum, Vatican, Roman Forum, gelato.", "/images/trips/Rome%20City%20Break.jpg", GetCity("Rome").Id),

                    NewTrip("London City Trip", "UK", "London", "Family", "Family",
                        new DateTime(2026, 5, 15), new DateTime(2026, 5, 21), 6, 1799, null, null, null, 12, 0,
                        "Big Ben, Tower of London, Harry Potter.", "/images/trips/London%20City%20Trip.jpg", GetCity("London").Id),

                    NewTrip("Tokyo Explorer", "Japan", "Tokyo", "Family", "Adventure",
                        new DateTime(2026, 10, 5), new DateTime(2026, 10, 13), 8, 2899, null, null, null, 10, 0,
                        "Anime, temples, sushi making, Mount Fuji.", "/images/trips/Tokyo%20Explorer.jpg", GetCity("Tokyo").Id),

                    NewTrip("New York Lights", "USA", "New York", "Family", "Family",
                        new DateTime(2026, 11, 15), new DateTime(2026, 11, 21), 6, 2299, null, null, null, 10, 0,
                        "Times Square, Statue of Liberty, Broadway.", "/images/trips/New%20York%20Lights.jpg", GetCity("New York").Id),

                    // Cheap (4)
                    NewTrip("Prague Old Town", "Czech Republic", "Prague", "Cheap", "Family",
                        new DateTime(2026, 3, 10), new DateTime(2026, 3, 14), 4, 699, 899, 649, DateTime.Today.AddDays(6), 20, 0,
                        "Castle, Old Town Square, beer tours.", "/images/trips/Prague%20Old%20Town.jpg", GetCity("Prague").Id),

                    NewTrip("Athens Quick Escape", "Greece", "Athens", "Cheap", "Family",
                        new DateTime(2026, 4, 20), new DateTime(2026, 4, 24), 4, 799, null, null, null, 18, 0,
                        "Acropolis, Plaka, Greek tavernas.", "/images/trips/Athens%20Quick%20Escape.jpg", GetCity("Athens").Id),

                    NewTrip("Bangkok & Temples", "Thailand", "Bangkok", "Cheap", "Adventure",
                        new DateTime(2026, 11, 1), new DateTime(2026, 11, 8), 7, 999, null, null, null, 15, 0,
                        "Grand Palace, floating markets, street food.", "/images/trips/Bangkok%20&%20Temples.jpg", GetCity("Bangkok").Id),

                    NewTrip("Toronto City", "Canada", "Toronto", "Cheap", "Family",
                        new DateTime(2026, 7, 1), new DateTime(2026, 7, 6), 5, 1099, null, null, null, 12, 0,
                        "CN Tower, Niagara Falls day trip.", "/images/trips/Toronto%20City.jpg", GetCity("Toronto").Id),

                    // Adventure (2)
                    NewTrip("Sydney Adventure", "Australia", "Sydney", "Adventure", "Adventure",
                        new DateTime(2026, 12, 1), new DateTime(2026, 12, 10), 9, 3199, null, null, null, 8, 16,
                        "Opera House, Bondi Beach, Blue Mountains.", "/images/trips/Sydney%20Adventure.jpg", GetCity("Sydney").Id),

                    NewTrip("Cape Town Nature", "South Africa", "Cape Town", "Adventure", "Adventure",
                        new DateTime(2026, 6, 15), new DateTime(2026, 6, 23), 8, 2499, null, null, null, 10, 12,
                        "Table Mountain, shark diving, safari.", "/images/trips/Cape%20Town%20Nature.jpg", GetCity("Cape Town").Id),

                    // Luxury (2)
                    NewTrip("Dubai Luxury Experience", "UAE", "Dubai", "Luxury", "Luxury",
                        new DateTime(2026, 2, 20), new DateTime(2026, 2, 27), 7, 3999, 4599, 3799, DateTime.Today.AddDays(4), 6, 21,
                        "Burj Khalifa, desert safaris, 7-star hotels.", "/images/trips/Dubai%20Luxury.jpg", GetCity("Dubai").Id),

                    NewTrip("Malaga Coast", "Spain", "Malaga", "Luxury", "Luxury",
                        new DateTime(2026, 6, 10), new DateTime(2026, 6, 17), 7, 1899, null, null, null, 15, 0,
                        "Costa del Sol, Picasso Museum, luxury resorts.", "/images/trips/Malaga%20Coast.jpg", GetCity("Malaga").Id),

                    // LastMinute (2)
                    NewTrip("Berlin History Tour", "Germany", "Berlin", "LastMinute", "Family",
                        new DateTime(2026, 2, 1), new DateTime(2026, 2, 4), 3, 499, 699, 449, DateTime.Today.AddDays(2), 12, 0,
                        "Last-minute! Berlin Wall, museums.", "/images/trips/Berlin%20History.jpg", GetCity("Berlin").Id),

                    NewTrip("Istanbul Weekend", "Turkey", "Istanbul", "LastMinute", "Family",
                        new DateTime(2026, 2, 8), new DateTime(2026, 2, 11), 3, 599, null, null, null, 15, 0,
                        "Hagia Sophia, Grand Bazaar, Bosphorus.", "/images/trips/Istanbul%20Weekend.jpg", GetCity("Istanbul").Id),

                    // AllInclusive (2)
                    NewTrip("Sharm All Inclusive", "Egypt", "Sharm El Sheikh", "AllInclusive", "Family",
                        new DateTime(2026, 3, 5), new DateTime(2026, 3, 12), 7, 1299, null, null, null, 25, 0,
                        "Red Sea diving, all-inclusive resort.", "/images/trips/Sharm%20All%20Inclusive.jpg", GetCity("Sharm El Sheikh").Id),

                    NewTrip("Bali Retreat", "Indonesia", "Bali", "AllInclusive", "Honeymoon",
                        new DateTime(2026, 9, 1), new DateTime(2026, 9, 10), 9, 2199, null, null, null, 10, 18,
                        "All-inclusive villas, temples, spa.", "/images/trips/Bali%20Retreat.jpg", GetCity("Bali").Id),
                };

                db.TripPackages.AddRange(trips);
                db.SaveChanges();
            }
        }

        private static City NewCity(string name, string country, string category, string imageUrl, string shortDesc)
            => new City { Name = name, Country = country, Category = category, ImageUrl = imageUrl, ShortDescription = shortDesc };

        private static Hotel NewHotel(int cityId, string name, int stars, decimal price, int rooms, string imageUrl, string location, string desc)
            => new Hotel { CityId = cityId, Name = name, Stars = stars, PricePerNight = price, AvailableRooms = rooms, ImageUrl = imageUrl, LocationText = location, Description = desc };

        private static TripPackage NewTrip(string title, string country, string destination, string category, string type,
            DateTime start, DateTime end, int nights, decimal price, decimal? oldPrice, decimal? discountPrice,
            DateTime? discountUntil, int rooms, int? minAge, string desc, string img, int? cityId)
            => new TripPackage
            {
                Title = title,
                Country = country,
                Destination = destination,
                Category = category,
                PackageType = type,
                StartDate = start,
                EndDate = end,
                Nights = nights,
                PricePerPerson = price,
                OldPrice = oldPrice,
                DiscountPrice = discountPrice,
                DiscountUntil = discountUntil,
                AvailableRooms = rooms,
                MinAge = minAge,
                Description = desc,
                MainImageUrl = img,
                CityId = cityId,
                IsVisible = true
            };
    }
}
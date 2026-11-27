using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;
using RecallWatch.Api.Data;
using RecallWatch.Api.Models;

namespace RecallWatch.Api.SeedData
{
    // Populates the database using the prepared CSV datasets.
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(
            RecallWatchDbContext context,
            string contentRootPath)
        {
            // Locates the folder containing the processed CSV files.
            string folder = Path.Combine(
                contentRootPath, "SeedData", "Processed");

            // Ensures that all required database migrations are applied.
            await context.Database.MigrateAsync();

            // Prevents accidentally importing duplicate seed records.
            // This importer is intended for an empty database.
            if (await context.Products.AnyAsync() ||
                await context.Recalls.AnyAsync() ||
                await context.RetailerNotices.AnyAsync())
            {
                Console.WriteLine(
                    "Database already contains records. Seeding skipped.");
                return;
            }

            // Maps CSV identifiers to newly created database entities.
            var products = new Dictionary<int, Product>();
            var recalls = new Dictionary<int, Recall>();

            // Ensures that either all records are saved or none are saved.
            await using var transaction =
                await context.Database.BeginTransactionAsync();

            try
            {
                // STEP 1: Import products.
                foreach (var row in ReadCsv(
                    Path.Combine(folder, "products.csv")))
                {
                    int seedId = int.Parse(row[0]);

                    var product = new Product
                    {
                        Name = row[1],
                        Brand = row[2],
                        Category = row[3]
                    };

                    products.Add(seedId, product);
                    context.Products.Add(product);
                }

                // STEP 2: Import government recall records.
                foreach (var row in ReadCsv(
                    Path.Combine(folder, "recalls.csv")))
                {
                    int seedId = int.Parse(row[0]);
                    int productSeedId = int.Parse(row[1]);

                    var recall = new Recall
                    {
                        Product = products[productSeedId],
                        Title = row[2],
                        Hazard = row[3],

                        // The government CSV provides the last-updated
                        // date, not the original publication date.
                        RecallDate = DateTime.ParseExact(
                            row[4],
                            "yyyy-MM-dd",
                            CultureInfo.InvariantCulture),

                        SourceUrl = row[5]
                    };

                    recalls.Add(seedId, recall);
                    context.Recalls.Add(recall);
                }

                // STEP 3: Import simulated retailer notices.
                foreach (var row in ReadCsv(
                    Path.Combine(folder, "retailer-notices.csv")))
                {
                    int recallSeedId = int.Parse(row[1]);

                    var notice = new RetailerNotice
                    {
                        Recall = recalls[recallSeedId],
                        RetailerName = row[2],
                        Status = row[3],
                        UpdatedAt = DateTime.Parse(
                            row[4],
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.RoundtripKind)
                            .ToUniversalTime()
                    };

                    context.RetailerNotices.Add(notice);
                }

                // Saves all records and their foreign-key relationships.
                await context.SaveChangesAsync();

                // Completes the database transaction.
                await transaction.CommitAsync();

                // Displays the final number of imported records.
                Console.WriteLine("Database seeded successfully!");

                Console.WriteLine(
                    $"Products: {await context.Products.CountAsync()}");

                Console.WriteLine(
                    $"Recalls: {await context.Recalls.CountAsync()}");

                Console.WriteLine(
                    $"Retailer Notices: " +
                    $"{await context.RetailerNotices.CountAsync()}");
            }
            catch
            {
                // Reverses the transaction if any import operation fails.
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Reads CSV files while correctly handling quoted text and commas.
        private static IEnumerable<string[]> ReadCsv(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "Required seed data file was not found.", filePath);
            }

            using var parser = new TextFieldParser(filePath);

            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;

            // Skips the CSV column headings.
            parser.ReadFields();

            // Returns each remaining CSV record.
            while (!parser.EndOfData)
            {
                string[]? fields = parser.ReadFields();

                if (fields != null)
                {
                    yield return fields;
                }
            }
        }
    }
}
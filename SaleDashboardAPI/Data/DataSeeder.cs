using SaleDashboardApi.Models;

namespace SaleDashboardApi.Data
{
    public class DataSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Sales.Any())
                return;

            var random = new Random();
            var categories = new[] { "Electronics", "Food", "Clothing", "Furniture" };
            var regions = new[] { "APAC", "EMEA", "US" };

            var sales = new List<Sale>();

            for (int i = 0; i < 1000; i++)
            {
                sales.Add(new Sale
                {
                    Sale_Date = DateTime.UtcNow.AddDays(-random.Next(0, 365)),
                    Product = $"Product {random.Next(1, 50)}",
                    Category = categories[random.Next(categories.Length)],
                    Region = regions[random.Next(regions.Length)],
                    Amount = random.Next(10, 1000)
                });
            }

            context.Sales.AddRange(sales);
            context.SaveChanges();
        }

    }
}

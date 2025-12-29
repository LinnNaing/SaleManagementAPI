using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SaleDashboardApi.DTOs;
using SaleDashboardApi.Models;

namespace SaleDashboardApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

        public DbSet<Sale> Sales => Set<Sale>();

        public async Task<List<SalesSummaryRawDto>> GetSalesSummaryRawAsync(DateTime? startDate, DateTime? endDate, string? category, string? region, string? groupBy)
        {
            var results = new List<SalesSummaryRawDto>();

            string groupColumn = groupBy switch
            {
                "Category" => "Category",
                "Region" => "Region",
                "Product" => "Product",
                "Month" => "strftime('%Y-%m', Sale_Date)",
                _ => "Category"
            };

            string sql = $@"SELECT 
                        COALESCE({groupColumn}, 'Unknown') AS Key,
                        SUM(Amount) AS Total,
                        COUNT(*) AS Count
                        FROM Sales
                        WHERE (@StartDate IS NULL OR Sale_Date >= @StartDate)
                          AND (@EndDate IS NULL OR Sale_Date <= @EndDate)
                          AND (@Category IS NULL OR Category = @Category)
                          AND (@Region IS NULL OR Region = @Region)
                        GROUP BY {groupColumn}
                        ORDER BY {groupColumn}
                    ";

            using var command = this.Database.GetDbConnection().CreateCommand();
            command.CommandText = sql;
            command.Parameters.Add(new SqliteParameter("@StartDate", startDate.HasValue ? startDate.Value : DBNull.Value));
            command.Parameters.Add(new SqliteParameter("@EndDate", endDate.HasValue ? endDate.Value : DBNull.Value));
            command.Parameters.Add(new SqliteParameter("@Category", string.IsNullOrEmpty(category) ? DBNull.Value : category));
            command.Parameters.Add(new SqliteParameter("@Region", string.IsNullOrEmpty(region) ? DBNull.Value : region));

            await this.Database.OpenConnectionAsync();

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(new SalesSummaryRawDto
                {
                    Key = reader.GetString(0),
                    Total = reader.GetDecimal(1),
                    Count = reader.GetInt32(2)
                });
            }

            return results;
        }

        private static readonly HashSet<string> AllowedGroupBy = new()
        {
            "Category", "Region", "Product", "Month"
        };

    }
}

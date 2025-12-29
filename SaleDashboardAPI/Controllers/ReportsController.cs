using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SaleDashboardApi.Data;
using SaleDashboardApi.DTOs;
using SaleDashboardApi.Utils;

namespace SaleDashboardApi.Controllers
{
    [ApiController]
    [Route("reports")]

    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IMemoryCache _cache;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(
            AppDbContext db,
            IMemoryCache cache,
            ILogger<ReportsController> logger)
        {
            _db = db;
            _cache = cache;
            _logger = logger;
        }

        [HttpGet("sales-summary")]
        [Authorize]
        public async Task<IActionResult> GetSalesSummary(
            [FromQuery] DateTime? FromDate,
            [FromQuery] DateTime? ToDate,
            [FromQuery] string? Category,
            [FromQuery] string? Region,
            [FromQuery] GroupByField? groupBy,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] ExportType export = ExportType.Json
        )
        {
            try
            {
                // -----------------------------
                // Validation
                // -----------------------------
                page = page <= 0 ? 1 : page;
                pageSize = pageSize <= 0 || pageSize > 100 ? 20 : pageSize;

                if (FromDate.HasValue && ToDate.HasValue && FromDate > ToDate)
                {
                    return BadRequest("FromDate must be earlier than ToDate.");
                }

                var cacheKey =
                    $"SalesSummary-{FromDate}-{ToDate}-{Category}-{Region}-{groupBy}-{page}-{pageSize}-{export}";

                if (!_cache.TryGetValue(cacheKey, out SalesSummaryDto? result))
                {
                    // -----------------------------
                    // Query
                    // -----------------------------
                    var salesList = await _db.Sales
                        .Where(s =>
                            (!FromDate.HasValue || s.Sale_Date >= FromDate.Value) &&
                            (!ToDate.HasValue || s.Sale_Date <= ToDate.Value) &&
                            (string.IsNullOrEmpty(Category) || s.Category == Category) &&
                            (string.IsNullOrEmpty(Region) || s.Region == Region))
                        .OrderByDescending(s => s.Sale_Date)
                        .ToListAsync();

                    // -----------------------------
                    // Summary
                    // -----------------------------
                    result = new SalesSummaryDto
                    {
                        TotalSales = salesList.Sum(s => s.Amount),
                        AverageSales = salesList.Any()
                            ? salesList.Average(s => s.Amount)
                            : 0,
                        Count = salesList.Count,

                        // 🔑 ALWAYS populate Items
                        Items = salesList
                            .Select(s => new SaleItemDto
                            {
                                Date = s.Sale_Date,
                                Product = s.Product,
                                Category = s.Category,
                                Region = s.Region,
                                Amount = s.Amount
                            })
                            .ToList()
                    };

                    // -----------------------------
                    // Grouping (Optional)
                    // -----------------------------
                    if (groupBy.HasValue)
                    {
                        IEnumerable<GroupedData> groupedData = groupBy.Value switch
                        {
                            GroupByField.Category => salesList
                                .GroupBy(s => s.Category)
                                .Select(g => new GroupedData
                                {
                                    Key = g.Key,
                                    Total = g.Sum(x => x.Amount),
                                    Count = g.Count()
                                }),

                            GroupByField.Region => salesList
                                .GroupBy(s => s.Region)
                                .Select(g => new GroupedData
                                {
                                    Key = g.Key,
                                    Total = g.Sum(x => x.Amount),
                                    Count = g.Count()
                                }),

                            GroupByField.Product => salesList
                                .GroupBy(s => s.Product)
                                .Select(g => new GroupedData
                                {
                                    Key = g.Key,
                                    Total = g.Sum(x => x.Amount),
                                    Count = g.Count()
                                }),

                            GroupByField.Month => salesList
                                .GroupBy(s => s.Sale_Date.Month)
                                .Select(g => new GroupedData
                                {
                                    Key = CultureInfo.CurrentCulture
                                        .DateTimeFormat
                                        .GetMonthName(g.Key),
                                    Total = g.Sum(x => x.Amount),
                                    Count = g.Count()
                                }),

                            _ => Enumerable.Empty<GroupedData>()
                        };

                        result.GroupedData = groupedData
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();
                    }
                    else
                    {
                        // Pagination only applies to Items when NOT grouped
                        result.Items = result.Items
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();
                    }

                    _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));
                }

                // -----------------------------
                // Export
                // -----------------------------
                var exportHelper = new SalesSummaryPdf(result);

                return export switch
                {
                    ExportType.Csv => File(
                        exportHelper.ExportCsv(),
                        "text/csv",
                        "sales_summary.csv"),

                    ExportType.Pdf => File(
                        exportHelper.ExportPdf(),
                        "application/pdf",
                        "sales_summary.pdf"),

                    _ => Ok(result)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating sales summary");
                return StatusCode(500, "Internal server error");
            }
        }

        // -----------------------------
        // Stored Procedure Example
        // -----------------------------
        [HttpGet("sales-summary-sp")]
        public async Task<IActionResult> GetSalesSummarySP(
            DateTime? FromDate,
            DateTime? ToDate,
            string? Category,
            string? Region,
            string? groupBy)
        {
            try
            {
                var result = await _db.GetSalesSummaryRawAsync(
                    FromDate, ToDate, Category, Region, groupBy);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in raw SQL sales summary");
                return StatusCode(500, "Internal server error");
            }
        }

        // -----------------------------
        // Enums
        // -----------------------------
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum ExportType
        {
            Json,
            Csv,
            Pdf
        }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum GroupByField
        {
            Category,
            Region,
            Product,
            Month
        }
    }
}

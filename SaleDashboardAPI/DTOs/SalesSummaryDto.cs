namespace SaleDashboardApi.DTOs
{
    public class SalesSummaryDto
    {
        public decimal TotalSales { get; set; }
        public decimal AverageSales { get; set; }
        public int Count { get; set; }
        public List<GroupedData> GroupedData { get; set; } = new();

        public List<SaleItemDto>? Items { get; set; }
    }

    public class SaleItemDto
    {
        public DateTime Date { get; set; }
        public string Product { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }


    public class GroupedData
    {
        public string Key { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public int Count { get; set; }
    }
    public class SalesSummaryRawDto
    {
        public string Key { get; set; } = string.Empty; // Category / Region / Month etc.
        public decimal Total { get; set; }
        public int Count { get; set; }
    }

}

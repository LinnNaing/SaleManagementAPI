using System.Text;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using SaleDashboardApi.DTOs;

namespace SaleDashboardApi.Utils
{
    public class SalesSummaryPdf
    {
        private readonly SalesSummaryDto _salesSummary;

        public SalesSummaryPdf(SalesSummaryDto salesSummary)
        {
            _salesSummary = salesSummary;
        }

        public byte[] ExportPdf()
        {
            var hasGroupedData = _salesSummary.GroupedData != null
                                 && _salesSummary.GroupedData.Any();

            using var stream = new MemoryStream();

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);

                    // ---------------- HEADER ----------------
                    page.Header()
                        .Text("Sales Summary Report")
                        .FontSize(18)
                        .Bold()
                        .AlignCenter();

                    page.Content().Column(column =>
                    {
                        // ---------------- SUMMARY ----------------
                        column.Item().Text($"Total Sales: {_salesSummary.TotalSales:F2}");
                        column.Item().Text($"Average Sales: {_salesSummary.AverageSales:F2}");
                        column.Item().Text($"Total Records: {_salesSummary.Count}");
                        column.Item().LineHorizontal(1);

                        // ---------------- GROUPED SUMMARY ----------------
                        if (hasGroupedData)
                        {
                            column.Item().PaddingTop(10)
                                .Text("Grouped Summary")
                                .Bold();

                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Text("Group").Bold();
                                    header.Cell().Text("Total").Bold();
                                    header.Cell().Text("Count").Bold();
                                });

                                foreach (var g in _salesSummary.GroupedData)
                                {
                                    table.Cell().Text(g.Key);
                                    table.Cell().Text(g.Total.ToString("F2"));
                                    table.Cell().Text(g.Count.ToString());
                                }
                            });

                            column.Item().LineHorizontal(1);
                        }

                        // ---------------- DETAILED TRANSACTIONS ----------------
                        column.Item().PaddingTop(10)
                            .Text("Detailed Transactions")
                            .Bold();

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(); // Date
                                columns.RelativeColumn(); // Product
                                columns.RelativeColumn(); // Category
                                columns.RelativeColumn(); // Region
                                columns.RelativeColumn(); // Amount
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Date").Bold();
                                header.Cell().Text("Product").Bold();
                                header.Cell().Text("Category").Bold();
                                header.Cell().Text("Region").Bold();
                                header.Cell().Text("Amount").Bold();
                            });

                            foreach (var item in _salesSummary.Items)
                            {
                                table.Cell().Text(item.Date.ToString("yyyy-MM-dd"));
                                table.Cell().Text(item.Product);
                                table.Cell().Text(item.Category);
                                table.Cell().Text(item.Region);
                                table.Cell().Text(item.Amount.ToString("F2"));
                            }
                        });
                    });
                });
            }).GeneratePdf(stream);

            return stream.ToArray();
        }

        public byte[] ExportCsv()
        {
            var sb = new StringBuilder();

            sb.AppendLine($"Total Sales,{_salesSummary.TotalSales:F2}");
            sb.AppendLine($"Average Sales,{_salesSummary.AverageSales:F2}");
            sb.AppendLine($"Total Records,{_salesSummary.Count}");
            sb.AppendLine();

            var hasGroupedData = _salesSummary.GroupedData != null
                                 && _salesSummary.GroupedData.Any();

            // Grouped Summary
            if (hasGroupedData)
            {
                sb.AppendLine("Grouped Summary");
                sb.AppendLine("Group,Total,Count");

                foreach (var g in _salesSummary.GroupedData)
                    sb.AppendLine($"{g.Key},{g.Total:F2},{g.Count}");

                sb.AppendLine();
            }

            // Detailed Transactions
            sb.AppendLine("Detailed Transactions");
            sb.AppendLine("Date,Product,Category,Region,Amount");

            foreach (var item in _salesSummary.Items)
            {
                sb.AppendLine(
                    $"{item.Date:yyyy-MM-dd}," +
                    $"{item.Product}," +
                    $"{item.Category}," +
                    $"{item.Region}," +
                    $"{item.Amount:F2}");
            }

            return Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
                .ToArray();
        }
    }
}

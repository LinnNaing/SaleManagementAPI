using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaleDashboardApi.Migrations
{
    /// <inheritdoc />
    public partial class RenameDateToSaleDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Date",
                table: "Sales",
                newName: "Sale_Date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Sale_Date",
                table: "Sales",
                newName: "Date");
        }
    }
}

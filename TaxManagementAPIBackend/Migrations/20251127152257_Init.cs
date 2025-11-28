using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaxManagementAPIBackend.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Taxes",
                columns: table => new
                {
                    TaxFormId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FilingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalTaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Taxes", x => x.TaxFormId);
                });

            migrationBuilder.InsertData(
                table: "Taxes",
                columns: new[] { "TaxFormId", "FilingDate", "FormType", "TotalTaxAmount", "UserId" },
                values: new object[,]
                {
                    { 1L, new DateTime(2024, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ABC", 1000m, "1" },
                    { 2L, new DateTime(2024, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "DEF", 2000m, "2" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Taxes");
        }
    }
}

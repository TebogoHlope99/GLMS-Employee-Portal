using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GLMS.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "Address", "Email", "Name", "Phone", "Region" },
                values: new object[,]
                {
                    { 1, "123 Main Street, Johannesburg, 2000", "contact@globalshipping.com", "Global Shipping Solutions", "+27 11 123 4567", "Africa" },
                    { 2, "45 Commerce Road, London, EC1A 1BB", "info@atlanticlogistics.com", "Atlantic Logistics Group", "+44 20 1234 5678", "Europe" },
                    { 3, "78 Harbour Drive, Sydney, NSW 2000", "operations@pacificcargo.com", "Pacific Cargo Express", "+61 2 9123 4567", "Asia Pacific" },
                    { 4, "1010 Logistics Avenue, New York, NY 10001", "dispatch@continentalfreight.com", "Continental Freight Services", "+1 212 555 0123", "North America" },
                    { 5, "15 Dock Road, Cape Town, 8001", "admin@southerncross.com", "Southern Cross Trading", "+27 21 555 9876", "Africa" }
                });

            migrationBuilder.InsertData(
                table: "Contracts",
                columns: new[] { "Id", "ClientId", "EndDate", "ServiceLevel", "SignedAgreementPath", "StartDate", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Premium", "/uploads/sample_contract_1.pdf", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Standard Logistics Agreement 2025" },
                    { 2, 2, new DateTime(2025, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard", "/uploads/sample_contract_2.pdf", new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "International Shipping Framework" },
                    { 3, 3, new DateTime(2025, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Express", null, new DateTime(2024, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Express Cargo Agreement" },
                    { 4, 4, new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bulk", "/uploads/sample_contract_4.pdf", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Bulk Freight Contract" },
                    { 5, 5, new DateTime(2025, 8, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standard", null, new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Regional Distribution Agreement" }
                });

            migrationBuilder.InsertData(
                table: "ServiceRequests",
                columns: new[] { "Id", "ContractId", "CostUSD", "CostZAR", "CreatedAt", "Description", "Status" },
                values: new object[,]
                {
                    { 1, 1, 12500.00m, 231250.00m, new DateTime(2025, 3, 15, 10, 30, 0, 0, DateTimeKind.Unspecified), "Shipment of 500 units of electronics from Shanghai to Johannesburg", "Completed" },
                    { 2, 2, 8750.00m, 161875.00m, new DateTime(2025, 4, 1, 14, 45, 0, 0, DateTimeKind.Unspecified), "Container shipment of textiles from Mumbai to London", "Completed" },
                    { 3, 1, 23400.00m, 432900.00m, new DateTime(2025, 4, 10, 9, 15, 0, 0, DateTimeKind.Unspecified), "Urgent air freight of medical supplies to Nairobi", "Pending" },
                    { 4, 3, 5600.00m, 103600.00m, new DateTime(2025, 4, 12, 11, 0, 0, 0, DateTimeKind.Unspecified), "Express delivery of automotive parts to Sydney warehouse", "Pending" },
                    { 5, 2, 4300.00m, 79550.00m, new DateTime(2025, 4, 5, 8, 20, 0, 0, DateTimeKind.Unspecified), "Routine cargo shipment: furniture and home goods", "Completed" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}

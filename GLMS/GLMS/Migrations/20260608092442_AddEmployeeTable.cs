using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GLMS.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "SubmittedAt",
                table: "ServiceRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedAt",
                table: "ServiceRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerifiedBy",
                table: "ServiceRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreatedAt", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 8, 9, 24, 41, 248, DateTimeKind.Utc).AddTicks(6462), "$2a$12$RqyD9JDZkJJsY/NawBsqSup1uk0HJI0ngYPk/lk5NIt6I00aM1EHW", "Verifier", "emp_verifier" },
                    { 2, new DateTime(2026, 6, 8, 9, 24, 41, 602, DateTimeKind.Utc).AddTicks(952), "$2a$12$MLMQS2saTnMlNAJdEoe/oOCzEBVqncHswRGEAcIEDoMzhn5X4N/FK", "Approver", "emp_approver" }
                });

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "SubmittedAt", "VerifiedAt", "VerifiedBy" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "SubmittedAt", "VerifiedAt", "VerifiedBy" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "SubmittedAt", "VerifiedAt", "VerifiedBy" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "SubmittedAt", "VerifiedAt", "VerifiedBy" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "SubmittedAt", "VerifiedAt", "VerifiedBy" },
                values: new object[] { null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropColumn(
                name: "SubmittedAt",
                table: "ServiceRequests");

            migrationBuilder.DropColumn(
                name: "VerifiedAt",
                table: "ServiceRequests");

            migrationBuilder.DropColumn(
                name: "VerifiedBy",
                table: "ServiceRequests");
        }
    }
}

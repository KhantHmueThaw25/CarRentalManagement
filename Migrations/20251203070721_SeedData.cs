using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2757), new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2768) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2769), new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2770) });

            migrationBuilder.InsertData(
                table: "Make",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2916), new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2916), "BMW", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2918), new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2918), "Toyota", "System" }
                });

            migrationBuilder.InsertData(
                table: "Model",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2968), new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2968), "i4", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2969), new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2970), "X5", "System" },
                    { 3, "System", new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2971), new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2971), "Prius", "System" },
                    { 4, "System", new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2972), new DateTime(2025, 12, 3, 15, 7, 21, 132, DateTimeKind.Local).AddTicks(2973), "C-HR", "System" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 27, 21, 56, 51, 3, DateTimeKind.Local).AddTicks(2439), new DateTime(2025, 11, 27, 21, 56, 51, 3, DateTimeKind.Local).AddTicks(2449) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 27, 21, 56, 51, 3, DateTimeKind.Local).AddTicks(2451), new DateTime(2025, 11, 27, 21, 56, 51, 3, DateTimeKind.Local).AddTicks(2452) });
        }
    }
}

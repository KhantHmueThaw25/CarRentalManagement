using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedUserRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "ad2bcf0c-20db-474f-8407-5a6b159518ba", null, "Administrator", "ADMINISTRATOR" },
                    { "bd2bcf0c-20db-474f-8407-5a6b159518bb", null, "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "3781efa7-66dc-47f0-860f-e506d04102e4", 0, "94ec6a23-840c-4251-853d-e4bb2eefb77f", "admin@localhost.com", true, "Admin", "User", false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEKI3Mn5BdTWzEaB8LB/6cOkdjurNLSlYy8f/qydaYhzIW3NzA0O3zedUxT+6u6OSkg==", null, false, "adb5e80e-743d-44c1-b9b5-08bcaa6037a4", false, "admin@localhost.com" });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4696), new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4707) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4709), new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4710) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4834), new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4835) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4836), new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4836) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4944), new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4944) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4946), new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4946) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4947), new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4947) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4948), new DateTime(2025, 12, 3, 16, 16, 43, 372, DateTimeKind.Local).AddTicks(4949) });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bd2bcf0c-20db-474f-8407-5a6b159518bb");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ad2bcf0c-20db-474f-8407-5a6b159518ba");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3781efa7-66dc-47f0-860f-e506d04102e4");

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8471), new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8482) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8484), new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8484) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8634), new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8634) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8636), new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8636) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8697), new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8698) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8699), new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8699) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8700), new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8701) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8702), new DateTime(2025, 12, 3, 16, 7, 47, 617, DateTimeKind.Local).AddTicks(8702) });
        }
    }
}

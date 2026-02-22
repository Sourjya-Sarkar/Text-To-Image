using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class loginFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "identity",
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { new Guid("6bba9ef1-2fec-44d9-87c2-556f1136bcfd"), new Guid("be46be6a-511b-46bc-ad06-0efd6ee72647") });

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("be46be6a-511b-46bc-ad06-0efd6ee72647"),
                columns: new[] { "ConcurrencyStamp", "JoinedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "4235b11b-ecdc-46f9-9544-5d4ff3645f46", new DateTime(2026, 2, 21, 20, 48, 59, 853, DateTimeKind.Utc).AddTicks(9409), "AQAAAAIAAYagAAAAEEmu9j9KP1I43ptegKcVs6Zh2GiMtRueU4yE8QMldsaxQBxaj2dj3UvOjBkn7pGHhA==", "42f7fed2-e317-45a6-a11a-33dbe6c6719f" });

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("c18365ae-e740-41fe-9c79-014c646815eb"),
                columns: new[] { "ConcurrencyStamp", "JoinedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e195f0b0-7613-44dc-aace-944ef48aaea1", new DateTime(2026, 2, 21, 20, 48, 59, 853, DateTimeKind.Utc).AddTicks(9378), "AQAAAAIAAYagAAAAEIf1hVRyHp8VDciWFlpiN2/UvD3PZ747C8CM3HbdpHvKgNgs6ZVlxyziA+fO4pa4SQ==", "4e5998ca-a2e5-411a-ab9a-673386269278" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("6bba9ef1-2fec-44d9-87c2-556f1136bcfd"), new Guid("be46be6a-511b-46bc-ad06-0efd6ee72647") });

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("be46be6a-511b-46bc-ad06-0efd6ee72647"),
                columns: new[] { "ConcurrencyStamp", "JoinedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "dcd86063-dcf6-4cc7-af9e-0cdc9782beb6", new DateTime(2026, 2, 21, 20, 29, 8, 911, DateTimeKind.Utc).AddTicks(9021), "AQAAAAIAAYagAAAAEM+wwQ1PkLddOKWTUpQKQoW02Kmc4ermUfi7JORM8OaDpxuRpDzcqZLuJ8O1FjErRw==", "43c9c407-1bfe-44e9-875b-3a0395110ee5" });

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("c18365ae-e740-41fe-9c79-014c646815eb"),
                columns: new[] { "ConcurrencyStamp", "JoinedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e5816059-1388-40d8-890d-a3f66de9c1da", new DateTime(2026, 2, 21, 20, 29, 8, 911, DateTimeKind.Utc).AddTicks(9009), "AQAAAAIAAYagAAAAEFt1lQ8h/4DvUW2o2JaOUvYcdyQVDgPBZoCB+uw1pI3J3JrjhjseCkfXgEjs1CuYwA==", "f05c0c32-3cf1-4cd1-8e10-b42fff02159c" });
        }
    }
}

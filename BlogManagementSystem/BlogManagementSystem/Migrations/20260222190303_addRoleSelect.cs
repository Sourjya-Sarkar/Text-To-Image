using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class addRoleSelect : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("be46be6a-511b-46bc-ad06-0efd6ee72647"),
                columns: new[] { "ConcurrencyStamp", "JoinedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b98b9115-37d6-4351-9e51-525c3170fe9f", new DateTime(2026, 2, 22, 19, 3, 2, 438, DateTimeKind.Utc).AddTicks(9290), "AQAAAAIAAYagAAAAEGH3e/9ayTZxu276a1skKMc5iWzQF64fgCAXaMx1VvQnUAqPiisUGsjzZbMTE+x60A==", "e4afdbd3-4509-47a3-a2b8-9e81d81249a5" });

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("c18365ae-e740-41fe-9c79-014c646815eb"),
                columns: new[] { "ConcurrencyStamp", "JoinedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3752d9c1-bd10-43c7-80a3-0a96fd005109", new DateTime(2026, 2, 22, 19, 3, 2, 438, DateTimeKind.Utc).AddTicks(9260), "AQAAAAIAAYagAAAAECpxjUQPhgg1hZP6+CkUzBJMcyH5Mhn6mENYrdq4w0Rn/7U5aVClZ1TIGeBptyQxOA==", "62346ed7-8c8a-46de-b5aa-15d4c3f7ef18" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}

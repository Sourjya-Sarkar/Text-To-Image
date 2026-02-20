using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class addedAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("c18365ae-e740-41fe-9c79-014c646815eb"),
                columns: new[] { "ConcurrencyStamp", "JoinedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9ef9acd7-4892-4796-92b3-bcead667971a", new DateTime(2026, 2, 20, 4, 31, 26, 992, DateTimeKind.Utc).AddTicks(5847), "AQAAAAIAAYagAAAAEELbWF3X9q8s6El9va3lGw1mMF+vzzrRiY4Upe6gc4eAz7c2jG4XJ277EnRebEGcHw==", "f8ac91d6-3100-4da2-b88f-52719c37491e" });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FullName", "JoinedDate", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("be46be6a-511b-46bc-ad06-0efd6ee72647"), 0, "10269568-8725-4ab7-a099-a56ff9297750", "admin2@blog.com", true, "Secondary Admin User", new DateTime(2026, 2, 20, 4, 31, 26, 992, DateTimeKind.Utc).AddTicks(5855), false, null, "ADMIN2@BLOG.COM", "ADMIN2@BLOG.COM", "AQAAAAIAAYagAAAAEHYB2R8RohRvFMevFPUwMVZBqqnUymsogZaTHXFqg3eyJ+6e2WAH4jGo2K7cbmHNHw==", null, false, new Guid("6bba9ef1-2fec-44d9-87c2-556f1136bcfd"), "3d5dd695-8a7c-4e37-943b-7c20791bb3ed", false, "admin2@blog.com" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("be46be6a-511b-46bc-ad06-0efd6ee72647"));

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("c18365ae-e740-41fe-9c79-014c646815eb"),
                columns: new[] { "ConcurrencyStamp", "JoinedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "cc0c045c-cf23-4f29-b654-793addc6a2e5", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "AQAAAAIAAYagAAAAEE7Vk/q+mHCdBCuoGDzIvwqKxZj5aY+arlZU8Qn7HLijcCwsZXWVJcuPQ1pecNwBzQ==", "0620ba94-9342-4f38-a9f8-58ce4ab86923" });
        }
    }
}

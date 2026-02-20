using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class phoneNumberConstraint : Migration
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
                values: new object[] { "f525d16e-c902-4bc5-a464-4c165051feea", new DateTime(2026, 2, 20, 5, 35, 27, 561, DateTimeKind.Utc).AddTicks(3315), "AQAAAAIAAYagAAAAEB+9LTNsrM1kiqkBpf7kFsdDdHxvTna5daDKuWGZe2O4Q2MIfy+fEV6jnbUbTZGDDg==", "5a871184-f0e0-4710-9a77-45d06ba46296" });

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("c18365ae-e740-41fe-9c79-014c646815eb"),
                columns: new[] { "ConcurrencyStamp", "JoinedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d5733752-65a7-4c67-884b-181b915cd8df", new DateTime(2026, 2, 20, 5, 35, 27, 561, DateTimeKind.Utc).AddTicks(3307), "AQAAAAIAAYagAAAAEE/7To7DiNPFKkPVhYdUEufkoNHJQY3nzR0UPrz5yjcHOiyvJtD8+oou0ioZIuGQmQ==", "940b037f-3ac3-4e25-b382-1cb64b36d7e8" });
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
                values: new object[] { "10269568-8725-4ab7-a099-a56ff9297750", new DateTime(2026, 2, 20, 4, 31, 26, 992, DateTimeKind.Utc).AddTicks(5855), "AQAAAAIAAYagAAAAEHYB2R8RohRvFMevFPUwMVZBqqnUymsogZaTHXFqg3eyJ+6e2WAH4jGo2K7cbmHNHw==", "3d5dd695-8a7c-4e37-943b-7c20791bb3ed" });

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("c18365ae-e740-41fe-9c79-014c646815eb"),
                columns: new[] { "ConcurrencyStamp", "JoinedDate", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9ef9acd7-4892-4796-92b3-bcead667971a", new DateTime(2026, 2, 20, 4, 31, 26, 992, DateTimeKind.Utc).AddTicks(5847), "AQAAAAIAAYagAAAAEELbWF3X9q8s6El9va3lGw1mMF+vzzrRiY4Upe6gc4eAz7c2jG4XJ277EnRebEGcHw==", "f8ac91d6-3100-4da2-b88f-52719c37491e" });
        }
    }
}

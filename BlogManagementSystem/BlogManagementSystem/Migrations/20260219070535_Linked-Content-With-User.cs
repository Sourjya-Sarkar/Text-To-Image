using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class LinkedContentWithUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Content",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Header = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Footer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Content", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Content_AspNetUsers_AuthorId",
                        column: x => x.AuthorId,
                        principalSchema: "identity",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("2503e155-e26f-43df-b964-4e1d2d568a6f"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "da5da1c7-47f3-4201-860b-cc67d3490ece", "AQAAAAIAAYagAAAAEIdnbTsqKD3M+sBjf0LKifgFcfxdqGst5kK5Y+Bul+XKURDZk1QxwBtLgKtflU7CgQ==", "ab3a6f59-ef7c-42c1-a61f-78303ed3166c" });

            migrationBuilder.CreateIndex(
                name: "IX_Content_AuthorId",
                schema: "identity",
                table: "Content",
                column: "AuthorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Content",
                schema: "identity");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("2503e155-e26f-43df-b964-4e1d2d568a6f"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f65e6d5f-4825-4865-af15-5438083d5ac4", "AQAAAAIAAYagAAAAED8OuhONGM/LUVC7W+rhj86+eP2JKz3sybJhHezYWzgbrlv/CRxEQuBI25mMJU5h2A==", "d1d9fc51-d389-401e-8e08-80b6b9a14f5d" });
        }
    }
}

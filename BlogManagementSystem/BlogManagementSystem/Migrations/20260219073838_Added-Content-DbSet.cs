using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddedContentDbSet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Content_AspNetUsers_AuthorId",
                schema: "identity",
                table: "Content");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Content",
                schema: "identity",
                table: "Content");

            migrationBuilder.RenameTable(
                name: "Content",
                schema: "identity",
                newName: "content",
                newSchema: "identity");

            migrationBuilder.RenameIndex(
                name: "IX_Content_AuthorId",
                schema: "identity",
                table: "content",
                newName: "IX_content_AuthorId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_content",
                schema: "identity",
                table: "content",
                column: "Id");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("2503e155-e26f-43df-b964-4e1d2d568a6f"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1987b61c-a73d-4263-91d4-65bf19b6e4d3", "AQAAAAIAAYagAAAAEH2sy7/pg+zcoGIceP73b47DWwyiJ+ZLVw27qRMwUBHW6h5nm7nNssSMCcCsdrLL7g==", "793f4bb9-1e71-4dfa-bce9-f7f4b7240545" });

            migrationBuilder.AddForeignKey(
                name: "FK_content_AspNetUsers_AuthorId",
                schema: "identity",
                table: "content",
                column: "AuthorId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_content_AspNetUsers_AuthorId",
                schema: "identity",
                table: "content");

            migrationBuilder.DropPrimaryKey(
                name: "PK_content",
                schema: "identity",
                table: "content");

            migrationBuilder.RenameTable(
                name: "content",
                schema: "identity",
                newName: "Content",
                newSchema: "identity");

            migrationBuilder.RenameIndex(
                name: "IX_content_AuthorId",
                schema: "identity",
                table: "Content",
                newName: "IX_Content_AuthorId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Content",
                schema: "identity",
                table: "Content",
                column: "Id");

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("2503e155-e26f-43df-b964-4e1d2d568a6f"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "da5da1c7-47f3-4201-860b-cc67d3490ece", "AQAAAAIAAYagAAAAEIdnbTsqKD3M+sBjf0LKifgFcfxdqGst5kK5Y+Bul+XKURDZk1QxwBtLgKtflU7CgQ==", "ab3a6f59-ef7c-42c1-a61f-78303ed3166c" });

            migrationBuilder.AddForeignKey(
                name: "FK_Content_AspNetUsers_AuthorId",
                schema: "identity",
                table: "Content",
                column: "AuthorId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

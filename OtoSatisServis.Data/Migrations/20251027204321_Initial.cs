using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtoSatisServis.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Araclar_Markalar_MarkaId1",
                table: "Araclar");

            migrationBuilder.DropIndex(
                name: "IX_Araclar_MarkaId1",
                table: "Araclar");

            migrationBuilder.DropColumn(
                name: "MarkaId1",
                table: "Araclar");

            migrationBuilder.AlterColumn<string>(
                name: "Notlar",
                table: "Araclar",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "MarkaId",
                table: "Araclar",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "Id", "Adi", "AktifMi", "EklemeTarihi", "Email", "KullaniciAdi", "RolId", "Sifre", "Soyadi", "Telefon" },
                values: new object[] { 1, "Admin", true, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "a@a.com", "admin", 1, "123", "User", "05458763447" });

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_MarkaId",
                table: "Araclar",
                column: "MarkaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Araclar_Markalar_MarkaId",
                table: "Araclar",
                column: "MarkaId",
                principalTable: "Markalar",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Araclar_Markalar_MarkaId",
                table: "Araclar");

            migrationBuilder.DropIndex(
                name: "IX_Araclar_MarkaId",
                table: "Araclar");

            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.AlterColumn<int>(
                name: "Notlar",
                table: "Araclar",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "MarkaId",
                table: "Araclar",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "MarkaId1",
                table: "Araclar",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_MarkaId1",
                table: "Araclar",
                column: "MarkaId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Araclar_Markalar_MarkaId1",
                table: "Araclar",
                column: "MarkaId1",
                principalTable: "Markalar",
                principalColumn: "Id");
        }
    }
}

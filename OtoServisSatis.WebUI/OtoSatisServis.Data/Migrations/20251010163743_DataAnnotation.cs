using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtoSatisServis.Data.Migrations
{
    /// <inheritdoc />
    public partial class DataAnnotation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Araclar_Markalar_MarkaId",
                table: "Araclar");

            migrationBuilder.DropIndex(
                name: "IX_Araclar_MarkaId",
                table: "Araclar");

            migrationBuilder.DropColumn(
                name: "Markaıd",
                table: "Araclar");

            migrationBuilder.AlterColumn<string>(
                name: "TcNo",
                table: "Musteriler",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(11)",
                oldMaxLength: 11,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MarkaId",
                table: "Araclar",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                name: "TcNo",
                table: "Musteriler",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(11)",
                oldMaxLength: 11);

            migrationBuilder.AlterColumn<int>(
                name: "MarkaId",
                table: "Araclar",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "Markaıd",
                table: "Araclar",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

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
    }
}

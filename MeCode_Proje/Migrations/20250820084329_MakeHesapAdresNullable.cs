using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeCode_Proje.Migrations
{
    /// <inheritdoc />
    public partial class MakeHesapAdresNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "hesapAdres",
                table: "Hesap",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Hesap",
                keyColumn: "hesapAdres",
                keyValue: null,
                column: "hesapAdres",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "hesapAdres",
                table: "Hesap",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}

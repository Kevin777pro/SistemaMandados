using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaMandados.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMotoModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Marca",
                table: "Motos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Modelo",
                table: "Motos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Placa",
                table: "Motos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Marca",
                table: "Motos");

            migrationBuilder.DropColumn(
                name: "Modelo",
                table: "Motos");

            migrationBuilder.DropColumn(
                name: "Placa",
                table: "Motos");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaMandados.API.Migrations
{
    /// <inheritdoc />
    public partial class FixMandadoClienteRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NombreCliente",
                table: "Mandados",
                newName: "Destino");

            migrationBuilder.AlterColumn<string>(
                name: "Direccion",
                table: "Mandados",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "ClienteID",
                table: "Mandados",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CostoMandado",
                table: "Mandados",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaMandado",
                table: "Mandados",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_Mandados_ClienteID",
                table: "Mandados",
                column: "ClienteID");

            migrationBuilder.AddForeignKey(
                name: "FK_Mandados_Clientes_ClienteID",
                table: "Mandados",
                column: "ClienteID",
                principalTable: "Clientes",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mandados_Clientes_ClienteID",
                table: "Mandados");

            migrationBuilder.DropIndex(
                name: "IX_Mandados_ClienteID",
                table: "Mandados");

            migrationBuilder.DropColumn(
                name: "ClienteID",
                table: "Mandados");

            migrationBuilder.DropColumn(
                name: "CostoMandado",
                table: "Mandados");

            migrationBuilder.DropColumn(
                name: "FechaMandado",
                table: "Mandados");

            migrationBuilder.RenameColumn(
                name: "Destino",
                table: "Mandados",
                newName: "NombreCliente");

            migrationBuilder.AlterColumn<string>(
                name: "Direccion",
                table: "Mandados",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}

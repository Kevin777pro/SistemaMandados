using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaMandados.API.Migrations
{
    /// <inheritdoc />
    public partial class RelacionMandadoMotorizadoMoto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClienteID",
                table: "Mandados");

            migrationBuilder.DropColumn(
                name: "FechaHoraAsignado",
                table: "Mandados");

            migrationBuilder.DropColumn(
                name: "FechaHoraCreacion",
                table: "Mandados");

            migrationBuilder.DropColumn(
                name: "FechaHoraFinalizado",
                table: "Mandados");

            migrationBuilder.DropColumn(
                name: "FotoComprobante",
                table: "Mandados");

            migrationBuilder.RenameColumn(
                name: "MotorizadoID",
                table: "Mandados",
                newName: "IDMotorizado");

            migrationBuilder.RenameColumn(
                name: "MotoID",
                table: "Mandados",
                newName: "IDMoto");

            migrationBuilder.AddColumn<string>(
                name: "NombreCliente",
                table: "Mandados",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Mandados_IDMoto",
                table: "Mandados",
                column: "IDMoto");

            migrationBuilder.CreateIndex(
                name: "IX_Mandados_IDMotorizado",
                table: "Mandados",
                column: "IDMotorizado");

            migrationBuilder.AddForeignKey(
                name: "FK_Mandados_Motorizados_IDMotorizado",
                table: "Mandados",
                column: "IDMotorizado",
                principalTable: "Motorizados",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Mandados_Motos_IDMoto",
                table: "Mandados",
                column: "IDMoto",
                principalTable: "Motos",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mandados_Motorizados_IDMotorizado",
                table: "Mandados");

            migrationBuilder.DropForeignKey(
                name: "FK_Mandados_Motos_IDMoto",
                table: "Mandados");

            migrationBuilder.DropIndex(
                name: "IX_Mandados_IDMoto",
                table: "Mandados");

            migrationBuilder.DropIndex(
                name: "IX_Mandados_IDMotorizado",
                table: "Mandados");

            migrationBuilder.DropColumn(
                name: "NombreCliente",
                table: "Mandados");

            migrationBuilder.RenameColumn(
                name: "IDMotorizado",
                table: "Mandados",
                newName: "MotorizadoID");

            migrationBuilder.RenameColumn(
                name: "IDMoto",
                table: "Mandados",
                newName: "MotoID");

            migrationBuilder.AddColumn<int>(
                name: "ClienteID",
                table: "Mandados",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraAsignado",
                table: "Mandados",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraCreacion",
                table: "Mandados",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraFinalizado",
                table: "Mandados",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FotoComprobante",
                table: "Mandados",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}

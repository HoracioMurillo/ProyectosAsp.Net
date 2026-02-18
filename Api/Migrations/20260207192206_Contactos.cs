using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortafolioNet.Migrations
{
    /// <inheritdoc />
    public partial class Contactos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FechaCreacion",
                table: "Contactos",
                newName: "FechaRegistro");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Contactos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FechaRegistro",
                table: "Contactos",
                newName: "FechaCreacion");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Contactos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}

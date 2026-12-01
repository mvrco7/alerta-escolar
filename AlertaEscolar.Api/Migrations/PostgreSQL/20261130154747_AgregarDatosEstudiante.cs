using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlertaEscolar.Api.Migrations.PostgreSQL
{
    /// <inheritdoc />
    public partial class AgregarDatosEstudiante : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NombreEstudiante",
                table: "Casos",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrimerApellidoEstudiante",
                table: "Casos",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SegundoApellidoEstudiante",
                table: "Casos",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NombreEstudiante",
                table: "Casos");

            migrationBuilder.DropColumn(
                name: "PrimerApellidoEstudiante",
                table: "Casos");

            migrationBuilder.DropColumn(
                name: "SegundoApellidoEstudiante",
                table: "Casos");
        }
    }
}

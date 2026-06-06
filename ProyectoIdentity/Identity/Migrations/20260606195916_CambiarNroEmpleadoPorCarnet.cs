using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoIdentity.Identity.Migrations
{
    /// <inheritdoc />
    public partial class CambiarNroEmpleadoPorCarnet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NroEmpleado",
                table: "AspNetUsers",
                newName: "Carnet");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Carnet",
                table: "AspNetUsers",
                newName: "NroEmpleado");
        }
    }
}

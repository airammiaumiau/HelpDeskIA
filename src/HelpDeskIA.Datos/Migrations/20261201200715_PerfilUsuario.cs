using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelpDeskIA.Datos.Migrations
{
    /// <inheritdoc />
    public partial class PerfilUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FotoPerfilUrl",
                table: "AspNetUsers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioVisible",
                table: "AspNetUsers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FotoPerfilUrl",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioVisible",
                table: "AspNetUsers");
        }
    }
}

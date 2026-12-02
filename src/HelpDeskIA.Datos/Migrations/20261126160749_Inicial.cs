using HelpDeskIA.Datos.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HelpDeskIA.Datos.Migrations;

[DbContext(typeof(HelpDeskIADbContext))]
[Migration("20261126160749_Inicial")]
public sealed partial class Inicial : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Partidas.Api.Persistencia.Migrations
{
    public partial class AdicionarTabuleiro : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Tabuleiro",
                table: "Salas",
                type: "varchar(9)",
                unicode: false,
                maxLength: 9,
                nullable: false,
                defaultValue: ".........");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tabuleiro",
                table: "Salas");
        }
    }
}

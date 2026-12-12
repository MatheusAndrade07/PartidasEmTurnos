using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Partidas.Api.Persistencia.Migrations
{
    public partial class VincularJogadores : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Acessos",
                columns: table => new
                {
                    SalaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Simbolo = table.Column<string>(type: "nvarchar(1)", nullable: false),
                    ResumoChave = table.Column<byte[]>(type: "binary(32)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Acessos", x => new { x.SalaId, x.Simbolo });
                    table.ForeignKey(
                        name: "FK_Acessos_Salas_SalaId",
                        column: x => x.SalaId,
                        principalTable: "Salas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Acessos");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Partidas.Api.Persistencia.Migrations
{
    public partial class CriarSalas : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Salas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Anfitriao = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Convidado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Versao = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Salas", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Salas");
        }
    }
}

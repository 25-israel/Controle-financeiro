using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace contasapg.Migrations
{
    /// <inheritdoc />
    public partial class AddGrupoIdToDespesaEReceitaV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "GrupoId",
                table: "Receitas",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GrupoId",
                table: "Despesas",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GrupoId",
                table: "Receitas");

            migrationBuilder.DropColumn(
                name: "GrupoId",
                table: "Despesas");
        }
    }
}

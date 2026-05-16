using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace contasapg.Migrations
{
    /// <inheritdoc />
    public partial class AddParcelasToCartao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompraId",
                table: "GastosNoCartao",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "ParcelaAtual",
                table: "GastosNoCartao",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalParcelas",
                table: "GastosNoCartao",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompraId",
                table: "GastosNoCartao");

            migrationBuilder.DropColumn(
                name: "ParcelaAtual",
                table: "GastosNoCartao");

            migrationBuilder.DropColumn(
                name: "TotalParcelas",
                table: "GastosNoCartao");
        }
    }
}

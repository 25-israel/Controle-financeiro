using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace contasapg.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusFlags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Recebido",
                table: "Receitas",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Pago",
                table: "GastosNoCartao",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Pago",
                table: "Despesas",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Recebido",
                table: "Receitas");

            migrationBuilder.DropColumn(
                name: "Pago",
                table: "GastosNoCartao");

            migrationBuilder.DropColumn(
                name: "Pago",
                table: "Despesas");
        }
    }
}

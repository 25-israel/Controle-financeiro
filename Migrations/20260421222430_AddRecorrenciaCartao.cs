using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace contasapg.Migrations
{
    /// <inheritdoc />
    public partial class AddRecorrenciaCartao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRecorrente",
                table: "GastosNoCartao",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRecorrente",
                table: "GastosNoCartao");
        }
    }
}

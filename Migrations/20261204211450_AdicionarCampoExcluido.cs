using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaControleAcademicoTp5.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarCampoExcluido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Excluido",
                table: "usuarios",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Excluido",
                table: "disciplinas",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Excluido",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "Excluido",
                table: "disciplinas");
        }
    }
}

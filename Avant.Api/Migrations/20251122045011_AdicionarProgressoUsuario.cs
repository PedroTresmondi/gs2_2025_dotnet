using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Avant.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarProgressoUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Progresso",
                table: "Usuarios",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Progresso",
                table: "Usuarios");
        }
    }
}

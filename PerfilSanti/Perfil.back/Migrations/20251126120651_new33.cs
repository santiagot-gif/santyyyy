using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Perfil.back.Migrations
{
    /// <inheritdoc />
    public partial class new33 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Descripcion",
                table: "Comentarios",
                newName: "Texto");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Texto",
                table: "Comentarios",
                newName: "Descripcion");
        }
    }
}

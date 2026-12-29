using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SeguiPOS_Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "niveles",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ver_credito = table.Column<bool>(type: "bit", nullable: false),
                    ver_tarifas = table.Column<bool>(type: "bit", nullable: false),
                    ver_alertas = table.Column<bool>(type: "bit", nullable: false),
                    ver_sus_ventas = table.Column<bool>(type: "bit", nullable: false),
                    activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_niveles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    pin_hash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    nivel_id = table.Column<int>(type: "int", nullable: false),
                    activo = table.Column<bool>(type: "bit", nullable: false),
                    permite_abrir_cajon = table.Column<bool>(type: "bit", nullable: false),
                    cve_xref = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    usuario_creacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    fecha_modificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    usuario_modificacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                    table.ForeignKey(
                        name: "FK_usuarios_niveles",
                        column: x => x.nivel_id,
                        principalTable: "niveles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_nivel_id",
                table: "usuarios",
                column: "nivel_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "niveles");
        }
    }
}

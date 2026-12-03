using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConectaInventory.Migrations
{
    /// <inheritdoc />
    public partial class Sprint05DashboardReportes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccesosDashboard",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Destino = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccesosDashboard", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccesosDashboard_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConfiguracionesDashboard",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    DiasPeriodo = table.Column<int>(type: "int", nullable: false),
                    DiasAlerta = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracionesDashboard", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccesosDashboard_UsuarioId_Destino",
                table: "AccesosDashboard",
                columns: new[] { "UsuarioId", "Destino" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccesosDashboard");

            migrationBuilder.DropTable(
                name: "ConfiguracionesDashboard");
        }
    }
}

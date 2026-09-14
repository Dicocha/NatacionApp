using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatacionApp.Migrations
{
    /// <inheritdoc />
    public partial class ModelosActualizados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ModalidadPreferida",
                table: "Usuarios",
                newName: "EmailVerificado");

            migrationBuilder.RenameColumn(
                name: "Activo",
                table: "Entrenadores",
                newName: "Contrato");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaTokenExpira",
                table: "Usuarios",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenVerificacion",
                table: "Usuarios",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EntrenadoresModalidades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EntrenadorId = table.Column<int>(type: "INTEGER", nullable: false),
                    Modalidad = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrenadoresModalidades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntrenadoresModalidades_Entrenadores_EntrenadorId",
                        column: x => x.EntrenadorId,
                        principalTable: "Entrenadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Horarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Dia = table.Column<int>(type: "INTEGER", nullable: false),
                    Hora = table.Column<TimeSpan>(type: "time", nullable: false),
                    Modalidad = table.Column<int>(type: "INTEGER", nullable: false),
                    CapacidadMaxima = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Horarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UsuariosHorarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UsuarioId = table.Column<int>(type: "INTEGER", nullable: false),
                    HorarioId = table.Column<int>(type: "INTEGER", nullable: false),
                    FechaInscripcion = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosHorarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsuariosHorarios_Horarios_HorarioId",
                        column: x => x.HorarioId,
                        principalTable: "Horarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UsuariosHorarios_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntrenadoresModalidades_EntrenadorId_Modalidad",
                table: "EntrenadoresModalidades",
                columns: new[] { "EntrenadorId", "Modalidad" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosHorarios_HorarioId",
                table: "UsuariosHorarios",
                column: "HorarioId");

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosHorarios_UsuarioId_HorarioId",
                table: "UsuariosHorarios",
                columns: new[] { "UsuarioId", "HorarioId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EntrenadoresModalidades");

            migrationBuilder.DropTable(
                name: "UsuariosHorarios");

            migrationBuilder.DropTable(
                name: "Horarios");

            migrationBuilder.DropColumn(
                name: "FechaTokenExpira",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "TokenVerificacion",
                table: "Usuarios");

            migrationBuilder.RenameColumn(
                name: "EmailVerificado",
                table: "Usuarios",
                newName: "ModalidadPreferida");

            migrationBuilder.RenameColumn(
                name: "Contrato",
                table: "Entrenadores",
                newName: "Activo");
        }
    }
}

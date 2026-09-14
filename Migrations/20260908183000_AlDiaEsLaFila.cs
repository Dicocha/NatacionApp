using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NatacionApp.Migrations
{
    /// <inheritdoc />
    public partial class AlDiaEsLaFila : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Activo",
                table: "MesesCancelados");

            migrationBuilder.DropColumn(
                name: "Anio",
                table: "MesesCancelados");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "MesesCancelados",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Anio",
                table: "MesesCancelados",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
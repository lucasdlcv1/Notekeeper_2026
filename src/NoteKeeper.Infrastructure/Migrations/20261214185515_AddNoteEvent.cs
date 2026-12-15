using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoteKeeper.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNoteEvent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AvisoMinutosAntes",
                table: "Notes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "DataEvento",
                table: "Notes",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "HoraEvento",
                table: "Notes",
                type: "time(0)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notes_IsDeleted_DataEvento",
                table: "Notes",
                columns: new[] { "IsDeleted", "DataEvento" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Notes_IsDeleted_DataEvento",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "AvisoMinutosAntes",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "DataEvento",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "HoraEvento",
                table: "Notes");
        }
    }
}

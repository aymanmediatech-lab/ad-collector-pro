using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdCollectorPro.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSavedCreatives : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SavedCreatives",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AdId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SavedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SavedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedCreatives", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SavedCreatives_Ads_AdId",
                        column: x => x.AdId,
                        principalTable: "Ads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SavedCreatives_AdId",
                table: "SavedCreatives",
                column: "AdId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SavedCreatives_SavedAt",
                table: "SavedCreatives",
                column: "SavedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SavedCreatives_SavedByUserId",
                table: "SavedCreatives",
                column: "SavedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SavedCreatives");
        }
    }
}

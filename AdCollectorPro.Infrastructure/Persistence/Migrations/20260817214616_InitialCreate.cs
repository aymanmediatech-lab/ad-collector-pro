using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdCollectorPro.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Advertisers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MetaPageId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    PageName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PageUrl = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    InstagramHandle = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Advertisers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SearchJobs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RawInput = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    InputType = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    AdvertiserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    TotalAdsFound = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    RequestedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SearchJobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SearchJobs_Advertisers_AdvertiserId",
                        column: x => x.AdvertiserId,
                        principalTable: "Advertisers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Ads",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AdvertiserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SearchJobId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MetaAdArchiveId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    AdLibraryUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    CreativeType = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    PrimaryText = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Headline = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CallToAction = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    MediaUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    ThumbnailUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    LandingPageUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    Platforms = table.Column<int>(type: "int", nullable: false),
                    ActiveVariationCount = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    WinningScore = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ads_Advertisers_AdvertiserId",
                        column: x => x.AdvertiserId,
                        principalTable: "Advertisers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ads_SearchJobs_SearchJobId",
                        column: x => x.SearchJobId,
                        principalTable: "SearchJobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ads_AdvertiserId_StartDate",
                table: "Ads",
                columns: new[] { "AdvertiserId", "StartDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Ads_AdvertiserId_WinningScore",
                table: "Ads",
                columns: new[] { "AdvertiserId", "WinningScore" });

            migrationBuilder.CreateIndex(
                name: "IX_Ads_MetaAdArchiveId",
                table: "Ads",
                column: "MetaAdArchiveId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ads_SearchJobId",
                table: "Ads",
                column: "SearchJobId");

            migrationBuilder.CreateIndex(
                name: "IX_Ads_Status",
                table: "Ads",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Advertisers_MetaPageId",
                table: "Advertisers",
                column: "MetaPageId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Advertisers_PageName",
                table: "Advertisers",
                column: "PageName");

            migrationBuilder.CreateIndex(
                name: "IX_SearchJobs_AdvertiserId",
                table: "SearchJobs",
                column: "AdvertiserId");

            migrationBuilder.CreateIndex(
                name: "IX_SearchJobs_CreatedAt",
                table: "SearchJobs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SearchJobs_RequestedByUserId",
                table: "SearchJobs",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SearchJobs_Status",
                table: "SearchJobs",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ads");

            migrationBuilder.DropTable(
                name: "SearchJobs");

            migrationBuilder.DropTable(
                name: "Advertisers");
        }
    }
}

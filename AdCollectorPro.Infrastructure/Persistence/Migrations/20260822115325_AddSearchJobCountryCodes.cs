using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdCollectorPro.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSearchJobCountryCodes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CountryCodes",
                table: "SearchJobs",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryCodes",
                table: "SearchJobs");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PixelPivotBD.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddShortTagline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ShortTagline",
                table: "SiteSettings",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);

            // Existing installations already have a SiteSettings row, which the seeder will not
            // touch. Give it a short header label so the header does not fall back to the long
            // SEO tagline and get truncated. Administrators can change it in Site Settings.
            migrationBuilder.Sql(@"
                UPDATE [SiteSettings]
                   SET [ShortTagline] = N'Moving & Shifting Experts'
                 WHERE [ShortTagline] IS NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShortTagline",
                table: "SiteSettings");
        }
    }
}

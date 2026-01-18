using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelAgencyApp.Migrations
{
    /// <inheritdoc />
    public partial class AddHotelGallery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GalleryImagesCsv",
                table: "Hotels",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GalleryImagesCsv",
                table: "Hotels");
        }
    }
}

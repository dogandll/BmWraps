using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BMWraps.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddShopMapEmbed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GoogleMapsEmbedUrl",
                table: "ShopContactSettings",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE ShopContactSettings
                SET GoogleMapsEmbedUrl = N'https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d188.01067450060913!2d28.965720737761178!3d41.06525920352557!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x14cab7cfedf5b1b5%3A0xe17bf18897434183!2sBM-WRAPS%20PPF%20-%20Cam%20Filmi!5e0!3m2!1str!2str!4v1797191886782!5m2!1str!2str'
                WHERE GoogleMapsEmbedUrl IS NULL OR LTRIM(RTRIM(GoogleMapsEmbedUrl)) = N''
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoogleMapsEmbedUrl",
                table: "ShopContactSettings");
        }
    }
}

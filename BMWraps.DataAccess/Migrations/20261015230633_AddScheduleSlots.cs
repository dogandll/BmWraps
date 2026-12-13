using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BMWraps.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddScheduleSlots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PreferredDate",
                table: "Quotes",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreferredTimeSlot",
                table: "Quotes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ScheduleSlots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SlotDate = table.Column<DateTime>(type: "date", nullable: false),
                    TimeSlot = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    QuoteId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduleSlots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScheduleSlots_Quotes_QuoteId",
                        column: x => x.QuoteId,
                        principalTable: "Quotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleSlots_QuoteId",
                table: "ScheduleSlots",
                column: "QuoteId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleSlots_SlotDate_TimeSlot",
                table: "ScheduleSlots",
                columns: new[] { "SlotDate", "TimeSlot" },
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScheduleSlots");

            migrationBuilder.DropColumn(
                name: "PreferredDate",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "PreferredTimeSlot",
                table: "Quotes");
        }
    }
}

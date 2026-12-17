using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationLoanDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "BorrowedAt",
                table: "Reservations",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "Reservations",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReturnedAt",
                table: "Reservations",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "UX_Reservations_UserId_BookId_Active",
                table: "Reservations",
                columns: new[] { "UserId", "BookId" },
                unique: true,
                filter: "\"Status\" IN ('Pending', 'Reserved', 'Borrowed')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Reservations_UserId_BookId_Active",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "BorrowedAt",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "ReturnedAt",
                table: "Reservations");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBranchesWaitlistNotificationsTransfers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Reservations_UserId_BookId_Active",
                table: "Reservations");

            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                table: "Reservations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RenewCount",
                table: "Reservations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "RenewedAt",
                table: "Reservations",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "Books",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                table: "BookCopies",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "BookCopies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Branches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ReservationId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransferRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BookCopyId = table.Column<Guid>(type: "uuid", nullable: false),
                    FromBranchId = table.Column<Guid>(type: "uuid", nullable: false),
                    ToBranchId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProcessedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransferRequests_BookCopies_BookCopyId",
                        column: x => x.BookCopyId,
                        principalTable: "BookCopies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransferRequests_Branches_FromBranchId",
                        column: x => x.FromBranchId,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransferRequests_Branches_ToBranchId",
                        column: x => x.ToBranchId,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransferRequests_Users_ProcessedByUserId",
                        column: x => x.ProcessedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransferRequests_Users_RequestedByUserId",
                        column: x => x.RequestedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WaitlistEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReservationId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    BookId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OfferedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WaitlistEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WaitlistEntries_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WaitlistEntries_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WaitlistEntries_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WaitlistEntries_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000100000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000100000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000100000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000200000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000200000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000200000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000300000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000300000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000300000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000400000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000400000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000400000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000500000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000500000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000500000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000600000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000600000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000600000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000700000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000700000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000700000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000800000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000800000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000800000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000900000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000900000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000900000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001000000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001000000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001000000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001100000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001100000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001100000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001200000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001200000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001200000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001300000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001300000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001300000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001400000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001400000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001400000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001500000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001500000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001500000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001600000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001600000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001600000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001700000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001700000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001700000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001800000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001800000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001800000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001900000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001900000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001900000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002000000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002000000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002000000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002100000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002100000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002100000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002200000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002200000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002200000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002300000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002300000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002300000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002400000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002400000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002400000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002500000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002500000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002500000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002600000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002600000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002600000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002700000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002700000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002700000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002800000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002800000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002800000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002900000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002900000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002900000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003000000001"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003000000002"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003000000003"),
                columns: new[] { "BranchId", "IsArchived" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), false });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222201"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222202"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222203"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222204"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222205"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222206"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222207"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222208"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222209"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222210"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222211"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222212"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222213"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222214"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222215"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222216"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222217"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222218"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222219"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222220"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222221"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222223"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222224"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222225"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222226"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222227"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222228"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222229"),
                column: "IsArchived",
                value: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222230"),
                column: "IsArchived",
                value: false);

            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Id", "Address", "Code", "CreatedAt", "IsActive", "Name", "Phone" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), "Số 1 Đại Cồ Việt, Hà Nội", "TT", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Chi nhánh Trung tâm", "024 3869 1234" });

            migrationBuilder.Sql("""
                UPDATE "BookCopies"
                SET "BranchId" = '55555555-5555-5555-5555-555555555501'
                WHERE "BranchId" IS NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_BranchId",
                table: "Reservations",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "UX_Reservations_UserId_BookId_Active",
                table: "Reservations",
                columns: new[] { "UserId", "BookId" },
                unique: true,
                filter: "\"Status\" IN ('Pending', 'Reserved', 'Borrowed', 'Waitlisted')");

            migrationBuilder.CreateIndex(
                name: "IX_BookCopies_BranchId_Status",
                table: "BookCopies",
                columns: new[] { "BranchId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Branches_Code",
                table: "Branches",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ReservationId_Type",
                table: "Notifications",
                columns: new[] { "ReservationId", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId_IsRead_CreatedAt",
                table: "Notifications",
                columns: new[] { "UserId", "IsRead", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_TransferRequests_BookCopyId",
                table: "TransferRequests",
                column: "BookCopyId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferRequests_FromBranchId",
                table: "TransferRequests",
                column: "FromBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferRequests_ProcessedByUserId",
                table: "TransferRequests",
                column: "ProcessedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferRequests_RequestedByUserId",
                table: "TransferRequests",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferRequests_Status",
                table: "TransferRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_TransferRequests_ToBranchId",
                table: "TransferRequests",
                column: "ToBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_WaitlistEntries_BookId_Status_CreatedAt",
                table: "WaitlistEntries",
                columns: new[] { "BookId", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_WaitlistEntries_BranchId",
                table: "WaitlistEntries",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_WaitlistEntries_ReservationId",
                table: "WaitlistEntries",
                column: "ReservationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WaitlistEntries_UserId_BookId_Status",
                table: "WaitlistEntries",
                columns: new[] { "UserId", "BookId", "Status" });

            migrationBuilder.AddForeignKey(
                name: "FK_BookCopies_Branches_BranchId",
                table: "BookCopies",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Branches_BranchId",
                table: "Reservations",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookCopies_Branches_BranchId",
                table: "BookCopies");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Branches_BranchId",
                table: "Reservations");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "TransferRequests");

            migrationBuilder.DropTable(
                name: "WaitlistEntries");

            migrationBuilder.DropTable(
                name: "Branches");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_BranchId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "UX_Reservations_UserId_BookId_Active",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_BookCopies_BranchId_Status",
                table: "BookCopies");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "RenewCount",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "RenewedAt",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "BookCopies");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "BookCopies");

            migrationBuilder.CreateIndex(
                name: "UX_Reservations_UserId_BookId_Active",
                table: "Reservations",
                columns: new[] { "UserId", "BookId" },
                unique: true,
                filter: "\"Status\" IN ('Pending', 'Reserved', 'Borrowed')");
        }
    }
}

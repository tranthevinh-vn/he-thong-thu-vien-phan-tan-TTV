using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserAuthProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Users",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Users",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111101"),
                columns: new[] { "Address", "PasswordHash", "Phone", "UpdatedAt" },
                values: new object[] { null, "AQAAAAIAAYagAAAAEIn8yBMrnqmhz2545bz6WaEFfxRUtwi0+zIxGRE8Pl/ThndN5owNe21KuzXqkARNgw==", null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111102"),
                columns: new[] { "Address", "PasswordHash", "Phone", "UpdatedAt" },
                values: new object[] { null, "AQAAAAIAAYagAAAAEIn8yBMrnqmhz2545bz6WaEFfxRUtwi0+zIxGRE8Pl/ThndN5owNe21KuzXqkARNgw==", null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111103"),
                columns: new[] { "Address", "PasswordHash", "Phone", "UpdatedAt" },
                values: new object[] { null, "AQAAAAIAAYagAAAAEIn8yBMrnqmhz2545bz6WaEFfxRUtwi0+zIxGRE8Pl/ThndN5owNe21KuzXqkARNgw==", null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111104"),
                columns: new[] { "Address", "PasswordHash", "Phone", "UpdatedAt" },
                values: new object[] { null, "AQAAAAIAAYagAAAAEIn8yBMrnqmhz2545bz6WaEFfxRUtwi0+zIxGRE8Pl/ThndN5owNe21KuzXqkARNgw==", null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Users");
        }
    }
}

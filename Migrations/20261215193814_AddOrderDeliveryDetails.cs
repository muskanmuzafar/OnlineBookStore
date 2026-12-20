using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineBookStore.Migrations;

/// <inheritdoc />
public partial class _20261215193814_AddOrderDeliveryDetails : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Address",
            table: "Orders",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "City",
            table: "Orders",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Email",
            table: "Orders",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "FullName",
            table: "Orders",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "OrderNotes",
            table: "Orders",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "PaymentMethod",
            table: "Orders",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "PhoneNumber",
            table: "Orders",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "PostalCode",
            table: "Orders",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Address",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "City",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "Email",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "FullName",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "OrderNotes",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "PaymentMethod",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "PhoneNumber",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "PostalCode",
            table: "Orders");
    }
}

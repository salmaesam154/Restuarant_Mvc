using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantManagement.Migrations
{
    /// <inheritdoc />
    public partial class add_order : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "orderItems");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "orderItems");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Order");

            migrationBuilder.RenameColumn(
                name: "PriceTotal",
                table: "Order",
                newName: "TotalPrice");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Order",
                newName: "Status");

            migrationBuilder.AddColumn<int>(
                name: "MenuItemId",
                table: "orderItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "orderItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "orderItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "SubTotal",
                table: "orderItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "CustomerEmail",
                table: "Order",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CustomerName",
                table: "Order",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CustomerPhone",
                table: "Order",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "OrderDate",
                table: "Order",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_orderItems_MenuItemId",
                table: "orderItems",
                column: "MenuItemId");

            migrationBuilder.CreateIndex(
                name: "IX_orderItems_OrderId",
                table: "orderItems",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_orderItems_Items_MenuItemId",
                table: "orderItems",
                column: "MenuItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_orderItems_Order_OrderId",
                table: "orderItems",
                column: "OrderId",
                principalTable: "Order",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_orderItems_Items_MenuItemId",
                table: "orderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_orderItems_Order_OrderId",
                table: "orderItems");

            migrationBuilder.DropIndex(
                name: "IX_orderItems_MenuItemId",
                table: "orderItems");

            migrationBuilder.DropIndex(
                name: "IX_orderItems_OrderId",
                table: "orderItems");

            migrationBuilder.DropColumn(
                name: "MenuItemId",
                table: "orderItems");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "orderItems");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "orderItems");

            migrationBuilder.DropColumn(
                name: "SubTotal",
                table: "orderItems");

            migrationBuilder.DropColumn(
                name: "CustomerEmail",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "CustomerName",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "CustomerPhone",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "OrderDate",
                table: "Order");

            migrationBuilder.RenameColumn(
                name: "TotalPrice",
                table: "Order",
                newName: "PriceTotal");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Order",
                newName: "Name");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "orderItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "orderItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Order",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}

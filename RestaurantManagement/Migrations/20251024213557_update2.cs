using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantManagement.Migrations
{
    /// <inheritdoc />
    public partial class update2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_orderItems_Items_MenuItemId",
                table: "orderItems");

            migrationBuilder.RenameColumn(
                name: "SubTotal",
                table: "orderItems",
                newName: "UnitPrice");

            migrationBuilder.RenameColumn(
                name: "MenuItemId",
                table: "orderItems",
                newName: "ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_orderItems_MenuItemId",
                table: "orderItems",
                newName: "IX_orderItems_ItemId");

            migrationBuilder.AddColumn<string>(
                name: "DeliveryAddress",
                table: "Order",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EstimatedDeliveryTime",
                table: "Order",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDelivery",
                table: "Order",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_orderItems_Items_ItemId",
                table: "orderItems",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_orderItems_Items_ItemId",
                table: "orderItems");

            migrationBuilder.DropColumn(
                name: "DeliveryAddress",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "EstimatedDeliveryTime",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "IsDelivery",
                table: "Order");

            migrationBuilder.RenameColumn(
                name: "UnitPrice",
                table: "orderItems",
                newName: "SubTotal");

            migrationBuilder.RenameColumn(
                name: "ItemId",
                table: "orderItems",
                newName: "MenuItemId");

            migrationBuilder.RenameIndex(
                name: "IX_orderItems_ItemId",
                table: "orderItems",
                newName: "IX_orderItems_MenuItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_orderItems_Items_MenuItemId",
                table: "orderItems",
                column: "MenuItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

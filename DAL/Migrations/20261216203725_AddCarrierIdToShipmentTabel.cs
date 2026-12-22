using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddCarrierIdToShipmentTabel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_TbShippmentStatus_TbCarriers",
            //    table: "TbShippmentStatus");

            //migrationBuilder.DropIndex(
            //    name: "IX_TbShippmentStatus_CarrierId",
            //    table: "TbShippmentStatus");

            migrationBuilder.AddColumn<Guid>(
                name: "CarrierId",
                table: "TbShippments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbShippments_CarrierId",
                table: "TbShippments",
                column: "CarrierId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbShippments_TbCarriers_CarrierId",
                table: "TbShippments",
                column: "CarrierId",
                principalTable: "TbCarriers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbShippments_TbCarriers_CarrierId",
                table: "TbShippments");

            migrationBuilder.DropIndex(
                name: "IX_TbShippments_CarrierId",
                table: "TbShippments");

            migrationBuilder.DropColumn(
                name: "CarrierId",
                table: "TbShippments");

            migrationBuilder.CreateIndex(
                name: "IX_TbShippmentStatus_CarrierId",
                table: "TbShippmentStatus",
                column: "CarrierId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbShippmentStatus_TbCarriers",
                table: "TbShippmentStatus",
                column: "CarrierId",
                principalTable: "TbCarriers",
                principalColumn: "Id");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddShippingFormFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AddressLine2",
                table: "TbUserSebders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactName",
                table: "TbUserSebders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDefaultAddress",
                table: "TbUserSebders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PhoneExtension",
                table: "TbUserSebders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "TbUserSebders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StateProvince",
                table: "TbUserSebders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AddressLine2",
                table: "TbUserReceivers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactName",
                table: "TbUserReceivers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDefaultAddress",
                table: "TbUserReceivers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PhoneExtension",
                table: "TbUserReceivers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "TbUserReceivers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StateProvince",
                table: "TbUserReceivers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TrackingNumber",
                table: "TbShippments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeliveryInstructions",
                table: "TbShippments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DropoffDate",
                table: "TbShippments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpectedDeliveryDate",
                table: "TbShippments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PackageTypeId",
                table: "TbShippments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PickupDate",
                table: "TbShippments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SendShipmentUpdates",
                table: "TbShippments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "TbPackageTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())")
                        .Annotation("Relational:DefaultConstraintName", "DF_TbPackageTypes_Id"),
                    PackageTypeAname = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PackageTypeEname = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CurrentState = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbPackageTypes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbShippments_PackageTypeId",
                table: "TbShippments",
                column: "PackageTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbShippments_TbPackageTypes",
                table: "TbShippments",
                column: "PackageTypeId",
                principalTable: "TbPackageTypes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbShippments_TbPackageTypes",
                table: "TbShippments");

            migrationBuilder.DropTable(
                name: "TbPackageTypes");

            migrationBuilder.DropIndex(
                name: "IX_TbShippments_PackageTypeId",
                table: "TbShippments");

            migrationBuilder.DropColumn(
                name: "AddressLine2",
                table: "TbUserSebders");

            migrationBuilder.DropColumn(
                name: "ContactName",
                table: "TbUserSebders");

            migrationBuilder.DropColumn(
                name: "IsDefaultAddress",
                table: "TbUserSebders");

            migrationBuilder.DropColumn(
                name: "PhoneExtension",
                table: "TbUserSebders");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "TbUserSebders");

            migrationBuilder.DropColumn(
                name: "StateProvince",
                table: "TbUserSebders");

            migrationBuilder.DropColumn(
                name: "AddressLine2",
                table: "TbUserReceivers");

            migrationBuilder.DropColumn(
                name: "ContactName",
                table: "TbUserReceivers");

            migrationBuilder.DropColumn(
                name: "IsDefaultAddress",
                table: "TbUserReceivers");

            migrationBuilder.DropColumn(
                name: "PhoneExtension",
                table: "TbUserReceivers");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "TbUserReceivers");

            migrationBuilder.DropColumn(
                name: "StateProvince",
                table: "TbUserReceivers");

            migrationBuilder.DropColumn(
                name: "DeliveryInstructions",
                table: "TbShippments");

            migrationBuilder.DropColumn(
                name: "DropoffDate",
                table: "TbShippments");

            migrationBuilder.DropColumn(
                name: "ExpectedDeliveryDate",
                table: "TbShippments");

            migrationBuilder.DropColumn(
                name: "PackageTypeId",
                table: "TbShippments");

            migrationBuilder.DropColumn(
                name: "PickupDate",
                table: "TbShippments");

            migrationBuilder.DropColumn(
                name: "SendShipmentUpdates",
                table: "TbShippments");

            migrationBuilder.AlterColumn<double>(
                name: "TrackingNumber",
                table: "TbShippments",
                type: "float",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}

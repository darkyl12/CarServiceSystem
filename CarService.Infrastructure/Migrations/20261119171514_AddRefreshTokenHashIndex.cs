using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRefreshTokenHashIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AvailabilitySlots_ServiceShop_ShopId",
                table: "AvailabilitySlots");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_ShopService_ShopServiceId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceShop_AspNetUsers_ManagerId",
                table: "ServiceShop");

            migrationBuilder.DropForeignKey(
                name: "FK_ShopService_ServiceShop_ShopId",
                table: "ShopService");

            migrationBuilder.DropForeignKey(
                name: "FK_ShopService_Services_ServiceId",
                table: "ShopService");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ShopService",
                table: "ShopService");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ServiceShop",
                table: "ServiceShop");

            migrationBuilder.RenameTable(
                name: "ShopService",
                newName: "ShopServices");

            migrationBuilder.RenameTable(
                name: "ServiceShop",
                newName: "Shops");

            migrationBuilder.RenameIndex(
                name: "IX_ShopService_ShopId_ServiceId",
                table: "ShopServices",
                newName: "IX_ShopServices_ShopId_ServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_ShopService_ServiceId",
                table: "ShopServices",
                newName: "IX_ShopServices_ServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_ServiceShop_ManagerId",
                table: "Shops",
                newName: "IX_Shops_ManagerId");

            migrationBuilder.AlterColumn<string>(
                name: "TokenHash",
                table: "RefreshTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ShopServices",
                table: "ShopServices",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Shops",
                table: "Shops",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AvailabilitySlots_Shops_ShopId",
                table: "AvailabilitySlots",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_ShopServices_ShopServiceId",
                table: "Bookings",
                column: "ShopServiceId",
                principalTable: "ShopServices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Shops_AspNetUsers_ManagerId",
                table: "Shops",
                column: "ManagerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ShopServices_Services_ServiceId",
                table: "ShopServices",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ShopServices_Shops_ShopId",
                table: "ShopServices",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AvailabilitySlots_Shops_ShopId",
                table: "AvailabilitySlots");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_ShopServices_ShopServiceId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Shops_AspNetUsers_ManagerId",
                table: "Shops");

            migrationBuilder.DropForeignKey(
                name: "FK_ShopServices_Services_ServiceId",
                table: "ShopServices");

            migrationBuilder.DropForeignKey(
                name: "FK_ShopServices_Shops_ShopId",
                table: "ShopServices");

            migrationBuilder.DropIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ShopServices",
                table: "ShopServices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Shops",
                table: "Shops");

            migrationBuilder.RenameTable(
                name: "ShopServices",
                newName: "ShopService");

            migrationBuilder.RenameTable(
                name: "Shops",
                newName: "ServiceShop");

            migrationBuilder.RenameIndex(
                name: "IX_ShopServices_ShopId_ServiceId",
                table: "ShopService",
                newName: "IX_ShopService_ShopId_ServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_ShopServices_ServiceId",
                table: "ShopService",
                newName: "IX_ShopService_ServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_Shops_ManagerId",
                table: "ServiceShop",
                newName: "IX_ServiceShop_ManagerId");

            migrationBuilder.AlterColumn<string>(
                name: "TokenHash",
                table: "RefreshTokens",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ShopService",
                table: "ShopService",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServiceShop",
                table: "ServiceShop",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AvailabilitySlots_ServiceShop_ShopId",
                table: "AvailabilitySlots",
                column: "ShopId",
                principalTable: "ServiceShop",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_ShopService_ShopServiceId",
                table: "Bookings",
                column: "ShopServiceId",
                principalTable: "ShopService",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceShop_AspNetUsers_ManagerId",
                table: "ServiceShop",
                column: "ManagerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ShopService_ServiceShop_ShopId",
                table: "ShopService",
                column: "ShopId",
                principalTable: "ServiceShop",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ShopService_Services_ServiceId",
                table: "ShopService",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

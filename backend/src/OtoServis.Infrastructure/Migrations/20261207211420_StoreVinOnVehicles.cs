using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtoServis.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class StoreVinOnVehicles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Vin",
                table: "Vehicles",
                type: "character varying(17)",
                maxLength: 17,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "Vehicles" AS v
                SET "Vin" = i."Vin"
                FROM "VehicleIdentities" AS i
                WHERE v."VehicleIdentityId" = i."Id";
                """);

            migrationBuilder.DropForeignKey(name: "FK_Vehicles_Identity", table: "Vehicles");
            migrationBuilder.DropIndex(name: "UX_Vehicles_Tenant_Identity", table: "Vehicles");
            migrationBuilder.DropIndex(name: "IX_Vehicles_VehicleIdentityId", table: "Vehicles");
            migrationBuilder.DropColumn(name: "VehicleIdentityId", table: "Vehicles");
            migrationBuilder.DropTable(name: "VehicleIdentities");

            migrationBuilder.CreateIndex(
                name: "UX_Vehicles_Tenant_Vin",
                table: "Vehicles",
                columns: new[] { "TenantId", "Vin" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Önceki QR kimlikleri VIN'den yeniden oluşturulamaz.
            throw new NotSupportedException("Eski araç karnelerine dönmek için geçiş öncesi veritabanı yedeğini kullanın.");
        }
    }
}

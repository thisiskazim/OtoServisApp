using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtoServis.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ImproveVehicleQrUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "Version",
                table: "Vehicles",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "Vehicles" SET "Version" = gen_random_uuid();
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "Version",
                table: "Vehicles",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            // The previous migration used a sentinel for unknown creation dates.
            // Keep the dates unknown and preserve the original links as active.
            migrationBuilder.Sql("""
                UPDATE "VehicleQrTags"
                SET "IsActive" = TRUE
                WHERE NOT "IsActive" AND "UpdatedAt" IS NULL
                    AND "CreatedAt" IN (
                        '-infinity'::timestamptz,
                        TIMESTAMPTZ '0001-01-01 00:00:00+00');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Version",
                table: "Vehicles");
        }
    }
}

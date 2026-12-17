using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtoServis.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVehicleQrTags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_Vehicles_TenantId_Id",
                table: "Vehicles",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.CreateTable(
                name: "QrTags",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QrTags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleQrTags",
                columns: table => new
                {
                    QrTagId = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleQrTags", x => new { x.QrTagId, x.TenantId });
                    table.ForeignKey(
                        name: "FK_VehicleQrTags_QrTags_QrTagId",
                        column: x => x.QrTagId,
                        principalTable: "QrTags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VehicleQrTags_Vehicles_TenantId_VehicleId",
                        columns: x => new { x.TenantId, x.VehicleId },
                        principalTable: "Vehicles",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VehicleQrTags_TenantId_VehicleId",
                table: "VehicleQrTags",
                columns: new[] { "TenantId", "VehicleId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VehicleQrTags");

            migrationBuilder.DropTable(
                name: "QrTags");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Vehicles_TenantId_Id",
                table: "Vehicles");
        }
    }
}

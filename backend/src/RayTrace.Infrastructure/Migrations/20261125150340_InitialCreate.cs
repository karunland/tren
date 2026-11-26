using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace RayTrace.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261125150340_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "gps_records",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RouterId = table.Column<string>(type: "text", nullable: false),
                MsgId = table.Column<long>(type: "bigint", nullable: false),
                Ts = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Lat = table.Column<double>(type: "double precision", nullable: false),
                Lon = table.Column<double>(type: "double precision", nullable: false),
                Route = table.Column<string>(type: "text", nullable: false),
                ChainageM = table.Column<double>(type: "double precision", nullable: false),
                DistanceToTrackM = table.Column<double>(type: "double precision", nullable: false),
                IsOutlier = table.Column<bool>(type: "boolean", nullable: false),
                InTunnel = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_gps_records", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "rail_records",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RouterId = table.Column<string>(type: "text", nullable: false),
                UnitId = table.Column<string>(type: "text", nullable: false),
                MsgId = table.Column<long>(type: "bigint", nullable: false),
                CanId = table.Column<int>(type: "integer", nullable: false),
                Ts = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                SessionId = table.Column<long>(type: "bigint", nullable: false),
                Sequence = table.Column<long>(type: "bigint", nullable: false),
                FirstSampleIndex = table.Column<long>(type: "bigint", nullable: false),
                RmsX = table.Column<double>(type: "double precision", nullable: false),
                RmsY = table.Column<double>(type: "double precision", nullable: false),
                RmsZ = table.Column<double>(type: "double precision", nullable: false),
                MaxMicroRmsX = table.Column<double>(type: "double precision", nullable: false),
                MaxMicroRmsY = table.Column<double>(type: "double precision", nullable: false),
                MaxMicroRmsZ = table.Column<double>(type: "double precision", nullable: false),
                PeakRawX = table.Column<int>(type: "integer", nullable: false),
                PeakRawY = table.Column<int>(type: "integer", nullable: false),
                PeakRawZ = table.Column<int>(type: "integer", nullable: false),
                PeakOffsetX = table.Column<int>(type: "integer", nullable: false),
                PeakOffsetY = table.Column<int>(type: "integer", nullable: false),
                PeakOffsetZ = table.Column<int>(type: "integer", nullable: false),
                SampleCount = table.Column<int>(type: "integer", nullable: false),
                Flags = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_rail_records", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_gps_records_RouterId_MsgId",
            table: "gps_records",
            columns: new[] { "RouterId", "MsgId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_gps_records_Ts",
            table: "gps_records",
            column: "Ts");

        migrationBuilder.CreateIndex(
            name: "IX_rail_records_RouterId_MsgId",
            table: "rail_records",
            columns: new[] { "RouterId", "MsgId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_rail_records_Ts",
            table: "rail_records",
            column: "Ts");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "gps_records");

        migrationBuilder.DropTable(
            name: "rail_records");
    }
}

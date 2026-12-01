using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace RayTrace.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261130202637_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "GpsRecords",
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
                table.PrimaryKey("PK_GpsRecords", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "RailRecords",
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
                table.PrimaryKey("PK_RailRecords", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Username = table.Column<string>(type: "text", nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: false),
                Role = table.Column<string>(type: "text", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "GpsRecords");

        migrationBuilder.DropTable(
            name: "RailRecords");

        migrationBuilder.DropTable(
            name: "Users");
    }
}

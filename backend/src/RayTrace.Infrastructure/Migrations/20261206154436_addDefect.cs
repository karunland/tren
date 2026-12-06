using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace RayTrace.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261206154436_addDefect : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Defects",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ChainageM = table.Column<double>(type: "double precision", nullable: false),
                Lat = table.Column<double>(type: "double precision", nullable: false),
                Lon = table.Column<double>(type: "double precision", nullable: false),
                Confidence = table.Column<double>(type: "double precision", nullable: false),
                PassCount = table.Column<int>(type: "integer", nullable: false),
                FirstSeenUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                LastSeenUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Defects", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DefectMeasurements",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                DefectId = table.Column<int>(type: "integer", nullable: false),
                TimestampUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ChainageM = table.Column<double>(type: "double precision", nullable: false),
                RmsZ = table.Column<double>(type: "double precision", nullable: false),
                MaxMicroRmsZ = table.Column<double>(type: "double precision", nullable: false),
                PeakRawZ = table.Column<int>(type: "integer", nullable: false),
                SessionId = table.Column<long>(type: "bigint", nullable: false),
                Sequence = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DefectMeasurements", x => x.Id);
                table.ForeignKey(
                    name: "FK_DefectMeasurements_Defects_DefectId",
                    column: x => x.DefectId,
                    principalTable: "Defects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DefectMeasurements_DefectId",
            table: "DefectMeasurements",
            column: "DefectId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DefectMeasurements");

        migrationBuilder.DropTable(
            name: "Defects");
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NeoAppAttendance.Api.Migrations;

/// <inheritdoc />
public partial class _20261229220928_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Companies",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RegistrationNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Companies", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Role = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
                table.ForeignKey(
                    name: "FK_Users_Companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "Companies",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Employees",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ManagerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                EmployeeNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DateJoinedUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employees", x => x.Id);
                table.ForeignKey(
                    name: "FK_Employees_Companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "Companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Employees_Users_ManagerUserId",
                    column: x => x.ManagerUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Employees_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Stations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Latitude = table.Column<double>(type: "float", nullable: false),
                Longitude = table.Column<double>(type: "float", nullable: false),
                GeofenceRadiusMeters = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Stations", x => x.Id);
                table.ForeignKey(
                    name: "FK_Stations_Companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "Companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Stations_Users_CreatedByUserId",
                    column: x => x.CreatedByUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Attendances",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClockInUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                ClockInStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClockInLatitude = table.Column<double>(type: "float", nullable: false),
                ClockInLongitude = table.Column<double>(type: "float", nullable: false),
                ClockInAccuracyMeters = table.Column<double>(type: "float", nullable: false),
                ClockInDeviceIdentifier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ClockInBiometricProof = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ClockOutUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                ClockOutStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ClockOutLatitude = table.Column<double>(type: "float", nullable: true),
                ClockOutLongitude = table.Column<double>(type: "float", nullable: true),
                ClockOutAccuracyMeters = table.Column<double>(type: "float", nullable: true),
                ClockOutDeviceIdentifier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClockOutBiometricProof = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Attendances", x => x.Id);
                table.ForeignKey(
                    name: "FK_Attendances_Companies_CompanyId",
                    column: x => x.CompanyId,
                    principalTable: "Companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Attendances_Employees_EmployeeId",
                    column: x => x.EmployeeId,
                    principalTable: "Employees",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Attendances_Stations_ClockInStationId",
                    column: x => x.ClockInStationId,
                    principalTable: "Stations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Attendances_Stations_ClockOutStationId",
                    column: x => x.ClockOutStationId,
                    principalTable: "Stations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Attendances_ClockInStationId",
            table: "Attendances",
            column: "ClockInStationId");

        migrationBuilder.CreateIndex(
            name: "IX_Attendances_ClockOutStationId",
            table: "Attendances",
            column: "ClockOutStationId");

        migrationBuilder.CreateIndex(
            name: "IX_Attendances_CompanyId_ClockInUtc",
            table: "Attendances",
            columns: new[] { "CompanyId", "ClockInUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_Attendances_EmployeeId_ClockInUtc",
            table: "Attendances",
            columns: new[] { "EmployeeId", "ClockInUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_Companies_RegistrationNumber",
            table: "Companies",
            column: "RegistrationNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Employees_CompanyId_EmployeeNumber",
            table: "Employees",
            columns: new[] { "CompanyId", "EmployeeNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Employees_ManagerUserId",
            table: "Employees",
            column: "ManagerUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Employees_UserId",
            table: "Employees",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Stations_CompanyId",
            table: "Stations",
            column: "CompanyId");

        migrationBuilder.CreateIndex(
            name: "IX_Stations_CreatedByUserId",
            table: "Stations",
            column: "CreatedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_CompanyId",
            table: "Users",
            column: "CompanyId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Attendances");

        migrationBuilder.DropTable(
            name: "Employees");

        migrationBuilder.DropTable(
            name: "Stations");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Companies");
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Graafikud.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddEstablishmentSchedulingSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AllowAutoSchedules",
                table: "Establishments",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "AutoPublishDeadlineDays",
                table: "Establishments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FreeShiftAllocationDays",
                table: "Establishments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "FreeShiftAllocationMode",
                table: "Establishments",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "FreeShiftAllocationPercent",
                table: "Establishments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaxShiftHours",
                table: "Establishments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaxVacationsPerMonth",
                table: "Establishments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinRestBetweenShiftsHours",
                table: "Establishments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinWeeklyRestHours",
                table: "Establishments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "NotifyOnScheduleChange",
                table: "Establishments",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RestDayDeadlineDay",
                table: "Establishments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SchedulePublicationDeadlineDay",
                table: "Establishments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SchedulePublishMode",
                table: "Establishments",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "VacationCarryOver",
                table: "Establishments",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "VacationDeadlineDay",
                table: "Establishments",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllowAutoSchedules",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "AutoPublishDeadlineDays",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "FreeShiftAllocationDays",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "FreeShiftAllocationMode",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "FreeShiftAllocationPercent",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "MaxShiftHours",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "MaxVacationsPerMonth",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "MinRestBetweenShiftsHours",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "MinWeeklyRestHours",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "NotifyOnScheduleChange",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "RestDayDeadlineDay",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "SchedulePublicationDeadlineDay",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "SchedulePublishMode",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "VacationCarryOver",
                table: "Establishments");

            migrationBuilder.DropColumn(
                name: "VacationDeadlineDay",
                table: "Establishments");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scheduler.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TaskSchedule",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServiceTypeCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TaskName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ClientCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ScheduleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ScheduleType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaskStartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TaskEndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    HolidayCalendarCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsManualConfirmation = table.Column<bool>(type: "bit", nullable: false),
                    IsStopAfterFirstSuccess = table.Column<bool>(type: "bit", nullable: false),
                    IsWaitTillDueTime = table.Column<bool>(type: "bit", nullable: false),
                    IsOccursOnDayOfMonth = table.Column<bool>(type: "bit", nullable: true),
                    OccursOnDayOfMonth = table.Column<int>(type: "int", nullable: true),
                    WeekOrdinal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MonthsInterval = table.Column<int>(type: "int", nullable: true),
                    Weekdays = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRecurring = table.Column<bool>(type: "bit", nullable: true),
                    OccursOnceAt = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OccuringEvery = table.Column<int>(type: "int", nullable: true),
                    OccuringTimeFrequency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OccuringStartTime = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OccuringEndTime = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Hash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskSchedule", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TaskSchedule_TaskId",
                table: "TaskSchedule",
                column: "TaskId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaskSchedule");
        }
    }
}

namespace Scheduler.TaskSchedules;

public class TaskSchedule
{
    public required TaskScheduleId Id { get; set; }

    public required TaskId TaskId { get; set; }

    public required string ServiceTypeCode { get; set; }

    public required string TaskName { get; set; }

    public required string ClientCode { get; set; }

    public required ScheduleId ScheduleId { get; set; }

    public ScheduleType ScheduleType { get; set; }

    public DateOnly TaskStartDate { get; set; }

    public DateOnly? TaskEndDate { get; set; }

    public required string HolidayCalendarCode { get; set; }

    public required string TimeZone { get; set; }

    public bool IsManualConfirmation { get; set; }

    public bool IsStopAfterFirstSuccess { get; set; }

    public bool IsWaitTillDueTime { get; set; }

    public bool? IsOccursOnDayOfMonth { get; set; }

    public int? OccursOnDayOfMonth { get; set; }

    public WeekOrdinal? WeekOrdinal { get; set; }

    public int? MonthsInterval { get; set; }

    public Weekdays? Weekdays { get; set; }

    public bool? IsRecurring { get; set; }

    public string? OccursOnceAt { get; set; }

    public int? OccuringEvery { get; set; }

    public Frequency? OccuringTimeFrequency { get; set; }

    public string? OccuringStartTime { get; set; }

    public string? OccuringEndTime { get; set; }

    public bool IsActive { get; set; }

    public DateTime LastModifiedUtc { get; set; }

    public required string Hash { get; set; }
}

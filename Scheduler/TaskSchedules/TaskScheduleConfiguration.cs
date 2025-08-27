using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Scheduler.TaskSchedules;

internal class TaskScheduleConfiguration : IEntityTypeConfiguration<TaskSchedule>
{
    public void Configure(EntityTypeBuilder<TaskSchedule> builder)
    {
        builder.ToTable("TaskSchedule");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasConversion(t => t.Value, t => new TaskScheduleId(t));

        builder.Property(t => t.TaskId)
            .IsRequired()
            .HasConversion(t => t.Value, t => new TaskId(t));

        builder.Property(t => t.ServiceTypeCode)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.TaskName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.ClientCode)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.ScheduleId)
            .IsRequired()
            .HasConversion(t => t.Value, t => new ScheduleId(t));

        builder.Property(t => t.HolidayCalendarCode)
           .IsRequired()
           .HasMaxLength(200);

        builder.Property(t => t.TimeZone)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.ScheduleType)
            .IsRequired()
            .HasConversion(t => t.ToString(), t => Extensions.ParseEnum<ScheduleType>(t, false));

        builder.Property(t => t.WeekOrdinal)
            .HasConversion(t => t.HasValue ? t.Value.ToString() : null, t => Extensions.ParseEnumOrNull<WeekOrdinal>(t, false));

        builder.Property(t => t.Weekdays)
            .HasConversion(t => t.HasValue ? t.Value.ToString() : null, t => Extensions.ParseEnumOrNull<Weekdays>(t, false));

        builder.Property(t => t.OccursOnceAt)
            .HasMaxLength(100);

        builder.Property(t => t.OccuringTimeFrequency)
            .HasConversion(t => t.HasValue ? t.Value.ToString() : null, t => Extensions.ParseEnumOrNull<Frequency>(t, false));

        builder.Property(t => t.OccuringStartTime)
            .HasMaxLength(100);

        builder.Property(t => t.OccuringEndTime)
            .HasMaxLength(100);

        builder.Property(t => t.Hash)
            .IsRequired()
            .HasMaxLength(64);

        builder.HasIndex(t => t.TaskId)
            .IsUnique();
    }
}

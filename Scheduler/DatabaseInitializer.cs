using System.Data;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Scheduler.TaskSchedules;

namespace Scheduler;

internal class DatabaseInitializer
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        context.Database.ExecuteSqlRaw("TRUNCATE TABLE [dbo].[TaskSchedule]");

        var connectionString = context.Database.GetConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Missing database connection string");

        BulkInsertMillionTaskSchedules(connectionString!);
    }

    private static void BulkInsertMillionTaskSchedules(string connectionString)
    {
        Console.WriteLine("Started");

        var table = new DataTable();
        table.Columns.Add("Id", typeof(Guid));
        table.Columns.Add("TaskId", typeof(Guid));
        table.Columns.Add("ServiceTypeCode", typeof(string));
        table.Columns.Add("TaskName", typeof(string));
        table.Columns.Add("ClientCode", typeof(string));
        table.Columns.Add("ScheduleId", typeof(Guid));
        table.Columns.Add("ScheduleType", typeof(string));
        table.Columns.Add("TaskStartDate", typeof(DateTime));
        table.Columns.Add("TaskEndDate", typeof(DateTime));
        table.Columns.Add("HolidayCalendarCode", typeof(string));
        table.Columns.Add("TimeZone", typeof(string));
        table.Columns.Add("IsManualConfirmation", typeof(bool));
        table.Columns.Add("IsStopAfterFirstSuccess", typeof(bool));
        table.Columns.Add("IsWaitTillDueTime", typeof(bool));
        table.Columns.Add("IsOccursOnDayOfMonth", typeof(bool));
        table.Columns.Add("OccursOnDayOfMonth", typeof(int));
        table.Columns.Add("WeekOrdinal", typeof(string));
        table.Columns.Add("MonthsInterval", typeof(int));
        table.Columns.Add("Weekdays", typeof(string));
        table.Columns.Add("IsRecurring", typeof(bool));
        table.Columns.Add("OccursOnceAt", typeof(string));
        table.Columns.Add("OccuringEvery", typeof(int));
        table.Columns.Add("OccuringTimeFrequency", typeof(string));
        table.Columns.Add("OccuringStartTime", typeof(string));
        table.Columns.Add("OccuringEndTime", typeof(string));
        table.Columns.Add("IsActive", typeof(bool));
        table.Columns.Add("LastModifiedUtc", typeof(DateTime));
        table.Columns.Add("Hash", typeof(string));

        var minutesInDay = 1440;
        var total = 100_000;

        string serviceType = "SERVICE";
        string client = "CLIENT";
        string tz = "UTC";
        string holidayCal = "DEFAULT";

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var nowUtc = DateTime.UtcNow;

        long insertedTotal = 0;

        using var conn = new SqlConnection(connectionString);
        conn.Open();
        using var bulk = new SqlBulkCopy(conn, SqlBulkCopyOptions.TableLock | SqlBulkCopyOptions.KeepNulls, null)
        {
            DestinationTableName = "dbo.TaskSchedule",
            BatchSize = 50_000,
            BulkCopyTimeout = 0
        };

        foreach (DataColumn col in table.Columns)
        {
            bulk.ColumnMappings.Add(col.ColumnName, col.ColumnName);
        }

        for (int i = 0; i < total; i++)
        {
            var id = Guid.NewGuid();
            var taskId = Guid.NewGuid();
            var scheduleId = Guid.NewGuid();

            int minuteIndex = i % minutesInDay;
            int hour = minuteIndex / 60;
            int minute = minuteIndex % 60;

            bool isRecurring = false;
            var scheduleType = ScheduleType.Daily.ToString();
            var occuringTimeFrequency = Frequency.Minutes.ToString();
            string occursOnceAt = new TimeOnly(hour, minute).ToString("HH:mm");

            string taskName = $"Task-{i + 1}";

            var taskStartDate = today.ToDateTime(new TimeOnly(0, 0));

            var hash = ComputeSha256Hex($"{taskId}{serviceType}{taskName}{client}{scheduleId}{scheduleType}{today}{isRecurring}{occursOnceAt}{occuringTimeFrequency}");

            table.Rows.Add(
                id,
                taskId,
                serviceType,
                taskName,
                client,
                scheduleId,
                scheduleType,
                taskStartDate,
                DBNull.Value,
                holidayCal,
                tz,
                false,
                false,
                false,
                DBNull.Value,
                DBNull.Value,
                DBNull.Value,
                DBNull.Value,
                DBNull.Value,
                isRecurring,
                occursOnceAt,
                DBNull.Value,
                occuringTimeFrequency,
                DBNull.Value,
                DBNull.Value,
                true,
                nowUtc,
                hash
            );

            if (table.Rows.Count >= 50_000)
            {
                bulk.WriteToServer(table);
                insertedTotal += table.Rows.Count;
                Console.WriteLine($"Inserted {insertedTotal:N0}");
                table.Clear();
            }
        }

        if (table.Rows.Count > 0)
        {
            bulk.WriteToServer(table);
            insertedTotal += table.Rows.Count;
            Console.WriteLine($"Inserted {insertedTotal:N0}");
            table.Clear();
        }

        Console.WriteLine("Completed");
    }

    private static string ComputeSha256Hex(string input)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
        var hash = SHA256.HashData(bytes);
        var sb = new StringBuilder(hash.Length * 2);
        foreach (var b in hash)
            sb.Append(b.ToString("x2"));
        return sb.ToString();
    }
}

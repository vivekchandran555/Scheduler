using Microsoft.EntityFrameworkCore;
using Scheduler.TaskSchedules;

namespace Scheduler;

internal class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<TaskSchedule> TaskSchedules => Set<TaskSchedule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}

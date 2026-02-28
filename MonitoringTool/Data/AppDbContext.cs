using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MonitoringTool.Models;

namespace MonitoringTool.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<TErpInstance> TErpInstances { get; set; }
        public DbSet<TErpInstanceType> TErpInstanceTypes { get; set; }
        public DbSet<TErpTask> TErpTasks { get; set; }
        public DbSet<TErpTaskAlignment> TErpTaskAlignments { get; set; }
        public DbSet<TErpTaskLog> TErpTaskLogs { get; set; }
        public DbSet<TErpTaskType> TErpTaskTypes { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Correct Project column mapping
            builder.Entity<TErpTaskAlignment>()
                .Property(a => a.ProjectId)
                .HasColumnName("ProjectId");

            builder.Entity<TErpTaskAlignment>()
                .Ignore("IProjectId");

            builder.Entity<TErpTaskAlignment>()
                .Property(a => a.FrequencyType)
                .HasColumnName("FrequencyType");

            builder.Entity<TErpTaskAlignment>()
                .Property(a => a.ExecutionTime)
                .HasColumnName("ExecutionTime");
        }
    }
}

using Microsoft.EntityFrameworkCore;
using EmployeeManagementBlazor.Models;

namespace EmployeeManagementBlazor.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectEmployee> ProjectEmployees { get; set; }
        public DbSet<WorkTask> Tasks { get; set; }
        public DbSet<PerformanceReview> PerformanceReviews { get; set; }
        public DbSet<Report> Reports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Employee configuration
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Salary).HasColumnType("decimal(18,2)");

                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Project configuration
            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
                entity.Property(p => p.ClientName).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Budget).HasColumnType("decimal(18,2)");

                entity.HasOne(p => p.ProjectManager)
                    .WithMany()
                    .HasForeignKey(p => p.ProjectManagerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ProjectEmployee configuration
            modelBuilder.Entity<ProjectEmployee>(entity =>
            {
                entity.HasKey(pe => pe.Id);
                entity.Property(pe => pe.HourlyRate).HasColumnType("decimal(18,2)");

                entity.HasOne(pe => pe.Project)
                    .WithMany(p => p.ProjectEmployees)
                    .HasForeignKey(pe => pe.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(pe => pe.Employee)
                    .WithMany(e => e.ProjectAssignments)
                    .HasForeignKey(pe => pe.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // WorkTask configuration
            modelBuilder.Entity<WorkTask>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Title).IsRequired().HasMaxLength(100);

                entity.HasOne(t => t.Project)
                    .WithMany(p => p.Tasks)
                    .HasForeignKey(t => t.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(t => t.AssignedTo)
                    .WithMany()
                    .HasForeignKey(t => t.AssignedToId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // PerformanceReview configuration
            modelBuilder.Entity<PerformanceReview>(entity =>
            {
                entity.HasKey(pr => pr.Id);

                entity.HasOne(pr => pr.Employee)
                    .WithMany(e => e.PerformanceReviews)
                    .HasForeignKey(pr => pr.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(pr => pr.ReviewedBy)
                    .WithMany()
                    .HasForeignKey(pr => pr.ReviewedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Report configuration
            modelBuilder.Entity<Report>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Title).IsRequired().HasMaxLength(100);

                entity.HasOne(r => r.CreatedBy)
                    .WithMany()
                    .HasForeignKey(r => r.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Project)
                    .WithMany(p => p.Reports)
                    .HasForeignKey(r => r.ProjectId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(r => r.Employee)
                    .WithMany()
                    .HasForeignKey(r => r.EmployeeId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}

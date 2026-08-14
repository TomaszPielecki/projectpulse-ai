using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementBlazor.Models
{
    public enum WorkTaskStatus
    {
        NotStarted,
        InProgress,
        InReview,
        Completed,
        Blocked,
        Cancelled
    }

    public enum TaskPriority
    {
        Low,
        Medium,
        High,
        Urgent
    }

    public enum ReportType
    {
        ProjectProgress,
        EmployeePerformance,
        TimeTracking,
        BudgetAnalysis,
        QualityAssurance,
        ClientFeedback,
        MonthlyReport,
        QuarterlyReport
    }

    public class WorkTask
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public WorkTaskStatus Status { get; set; }

        public TaskPriority Priority { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public int AssignedToId { get; set; }
        public Employee AssignedTo { get; set; } = null!;

        public DateTime CreatedDate { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? CompletedDate { get; set; }

        public int EstimatedHours { get; set; }

        public int ActualHours { get; set; }
    }

    public class PerformanceReview
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public DateTime ReviewDate { get; set; }

        public DateTime PeriodStart { get; set; }

        public DateTime PeriodEnd { get; set; }

        [Range(1, 10)]
        public int OverallScore { get; set; }

        public string? Goals { get; set; }

        public string? Achievements { get; set; }

        public string? AreasForImprovement { get; set; }

        public string? Comments { get; set; }

        public int ReviewedById { get; set; }
        public Employee ReviewedBy { get; set; } = null!;
    }

    public class Report
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string? Content { get; set; }

        public ReportType Type { get; set; }

        public DateTime ReportDate { get; set; }

        public int CreatedById { get; set; }
        public Employee CreatedBy { get; set; } = null!;

        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }
    }
}

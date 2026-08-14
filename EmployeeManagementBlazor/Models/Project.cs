using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementBlazor.Models
{
    public enum ProjectStatus
    {
        Planning,
        InProgress,
        OnHold,
        Completed,
        Delayed,
        Cancelled
    }

    public enum ProjectPriority
    {
        Low,
        Medium,
        High,
        Urgent
    }

    public enum ProjectRole
    {
        ProjectManager,
        TechnicalLead,
        Developer,
        Designer,
        QAEngineer,
        BusinessAnalyst,
        DevOpsEngineer,
        Consultant
    }

    public class Project
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [StringLength(100)]
        public string ClientName { get; set; } = string.Empty;

        public ProjectStatus Status { get; set; }

        public ProjectPriority Priority { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Budget { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime Deadline { get; set; }

        public DateTime? CompletionDate { get; set; }

        public int ProjectManagerId { get; set; }
        public Employee ProjectManager { get; set; } = null!;

        // Navigation properties
        public List<ProjectEmployee> ProjectEmployees { get; set; } = new();
        public List<WorkTask> Tasks { get; set; } = new();
        public List<Report> Reports { get; set; } = new();
    }

    public class ProjectEmployee
    {
        public int Id { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public ProjectRole Role { get; set; }

        public DateTime AssignedDate { get; set; }

        public DateTime? UnassignedDate { get; set; }

        public int EstimatedHours { get; set; }

        public int ActualHours { get; set; }

        [Range(0, double.MaxValue)]
        public decimal HourlyRate { get; set; }

        public bool IsActive => UnassignedDate == null;
    }
}

using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementBlazor.Models
{
    public enum Department
    {
        IT,
        HR,
        Marketing,
        Sales,
        Finance,
        Operations
    }

    public enum Position
    {
        Manager,
        SeniorDeveloper,
        Developer,
        JuniorDeveloper,
        QAEngineer,
        ProjectManager,
        BusinessAnalyst,
        DevOpsEngineer,
        UIUXDesigner,
        SalesRepresentative,
        HRSpecialist,
        AccountManager,
        DataAnalyst,
        SystemAdmin,
        TechnicalWriter
    }

    public enum EmploymentType
    {
        FullTime,
        PartTime,
        Contract,
        Intern
    }

    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public Department Department { get; set; }

        public Position Position { get; set; }

        public EmploymentType EmploymentType { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }

        public DateTime HireDate { get; set; }

        public DateTime? TerminationDate { get; set; }

        public bool IsActive => TerminationDate == null;

        public string FullName => $"{FirstName} {LastName}";

        // Navigation properties
        public List<ProjectEmployee> ProjectAssignments { get; set; } = new();
        public List<PerformanceReview> PerformanceReviews { get; set; } = new();
    }
}

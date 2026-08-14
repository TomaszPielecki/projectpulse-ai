using EmployeeManagementBlazor.Data;
using EmployeeManagementBlazor.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementBlazor.Services;

public sealed record DemoDataResult(int EmployeesAdded, int ProjectsAdded, int AssignmentsAdded);

public class BankingDemoDataService
{
    private readonly EmployeeDbContext _context;

    public BankingDemoDataService(EmployeeDbContext context)
    {
        _context = context;
    }

    public async Task<DemoDataResult> AddBankingDemoDataAsync()
    {
        var referenceDate = DateTime.Today;
        var aiGovernanceProjectName = $"{referenceDate.Year} AI Governance Register";
        var regulatoryReportingProjectName = $"Regulatory Reporting Data Hub {referenceDate.Year}";
        var employeesAdded = 0;
        var projectsAdded = 0;
        var assignmentsAdded = 0;

        var demoEmployees = new[]
        {
            new Employee
            {
                FirstName = "Marta", LastName = "Kaczor", Email = "marta.kaczor@bankdemo.pl",
                PhoneNumber = "+48 500 100 201", Department = Department.Finance,
                Position = Position.BusinessAnalyst, EmploymentType = EmploymentType.FullTime,
                Salary = 13800, HireDate = referenceDate.AddYears(-5).AddMonths(-2)
            },
            new Employee
            {
                FirstName = "Adam", LastName = "Lewandowski", Email = "adam.lewandowski@bankdemo.pl",
                PhoneNumber = "+48 500 100 202", Department = Department.IT,
                Position = Position.SeniorDeveloper, EmploymentType = EmploymentType.FullTime,
                Salary = 18200, HireDate = referenceDate.AddYears(-4).AddMonths(-6)
            },
            new Employee
            {
                FirstName = "Karolina", LastName = "Wrona", Email = "karolina.wrona@bankdemo.pl",
                PhoneNumber = "+48 500 100 203", Department = Department.Operations,
                Position = Position.DataAnalyst, EmploymentType = EmploymentType.FullTime,
                Salary = 12600, HireDate = referenceDate.AddYears(-2).AddMonths(-3)
            },
            new Employee
            {
                FirstName = "Bartosz", LastName = "Mazur", Email = "bartosz.mazur@bankdemo.pl",
                PhoneNumber = "+48 500 100 204", Department = Department.IT,
                Position = Position.DevOpsEngineer, EmploymentType = EmploymentType.Contract,
                Salary = 17100, HireDate = referenceDate.AddYears(-1).AddMonths(-8)
            },
            new Employee
            {
                FirstName = "Natalia", LastName = "Sikora", Email = "natalia.sikora@bankdemo.pl",
                PhoneNumber = "+48 500 100 205", Department = Department.IT,
                Position = Position.ProjectManager, EmploymentType = EmploymentType.FullTime,
                Salary = 19600, HireDate = referenceDate.AddYears(-6)
            },
            new Employee
            {
                FirstName = "Igor", LastName = "Nowicki", Email = "igor.nowicki@bankdemo.pl",
                PhoneNumber = "+48 500 100 206", Department = Department.Finance,
                Position = Position.DataAnalyst, EmploymentType = EmploymentType.FullTime,
                Salary = 14200, HireDate = referenceDate.AddMonths(-11)
            }
        };

        foreach (var employee in demoEmployees)
        {
            var exists = await _context.Employees.AnyAsync(e => e.Email == employee.Email);
            if (!exists)
            {
                _context.Employees.Add(employee);
                employeesAdded++;
            }
        }

        await _context.SaveChangesAsync();

        var projectManager = await _context.Employees.FirstAsync(e => e.Email == "natalia.sikora@bankdemo.pl");
        var techLead = await _context.Employees.FirstAsync(e => e.Email == "adam.lewandowski@bankdemo.pl");
        var analyst = await _context.Employees.FirstAsync(e => e.Email == "karolina.wrona@bankdemo.pl");
        var devOps = await _context.Employees.FirstAsync(e => e.Email == "bartosz.mazur@bankdemo.pl");
        var businessAnalyst = await _context.Employees.FirstAsync(e => e.Email == "marta.kaczor@bankdemo.pl");
        var riskAnalyst = await _context.Employees.FirstAsync(e => e.Email == "igor.nowicki@bankdemo.pl");

        var demoProjects = new[]
        {
            new Project
            {
                Name = aiGovernanceProjectName, ClientName = "Model Risk & Compliance Office",
                Description = "Rejestr przypadków użycia AI/ML w banku: właściciele modeli, ryzyko, klasyfikacja, ścieżka akceptacji i audyt decyzji.",
                Status = ProjectStatus.InProgress, Priority = ProjectPriority.Urgent,
                Budget = 215000, StartDate = referenceDate.AddMonths(-3).AddDays(-10),
                Deadline = referenceDate.AddDays(24), ProjectManagerId = projectManager.Id
            },
            new Project
            {
                Name = "Instant Payments Fraud Radar", ClientName = "Payments Security Team",
                Description = "Dashboard i scoring transakcji natychmiastowych: alerty fraudowe, reguły ryzyka i monitoring SLA operacyjnego.",
                Status = ProjectStatus.Delayed, Priority = ProjectPriority.High,
                Budget = 188000, StartDate = referenceDate.AddMonths(-6).AddDays(-5),
                Deadline = referenceDate.AddDays(-9), ProjectManagerId = projectManager.Id
            },
            new Project
            {
                Name = "Operational Resilience Control Room", ClientName = "IT Risk & Cyber Resilience",
                Description = "Widok odporności operacyjnej usług krytycznych: incydenty, dostawcy, RTO/RPO, testy ciągłości i alerty zarządcze.",
                Status = ProjectStatus.InProgress, Priority = ProjectPriority.High,
                Budget = 156000, StartDate = referenceDate.AddMonths(-2).AddDays(-12),
                Deadline = referenceDate.AddMonths(2).AddDays(8), ProjectManagerId = projectManager.Id
            },
            new Project
            {
                Name = regulatoryReportingProjectName, ClientName = "Finance Reporting Office",
                Description = "Automatyzacja walidacji i paczkowania danych do cyklicznych raportów regulacyjnych oraz ślad audytowy zmian.",
                Status = ProjectStatus.Planning, Priority = ProjectPriority.Medium,
                Budget = 104000, StartDate = referenceDate.AddDays(10),
                Deadline = referenceDate.AddMonths(4).AddDays(4), ProjectManagerId = businessAnalyst.Id
            },
            new Project
            {
                Name = "GenAI Knowledge Assistant for Service Desk", ClientName = "Internal IT Service Desk",
                Description = "Asystent GenAI dla procedur operacyjnych: wyszukiwanie w dokumentacji, odpowiedzi z cytowaniem źródeł i ocena jakości odpowiedzi.",
                Status = ProjectStatus.Planning, Priority = ProjectPriority.High,
                Budget = 86000, StartDate = referenceDate.AddDays(14),
                Deadline = referenceDate.AddMonths(3).AddDays(2), ProjectManagerId = projectManager.Id
            },
            new Project
            {
                Name = "Credit Risk Scoring API v2", ClientName = "Credit Risk Department",
                Description = "Nowa wersja API scoringowego z wyjaśnialnymi regułami, monitoringiem driftu danych i endpointem dla aplikacji doradców.",
                Status = ProjectStatus.InProgress, Priority = ProjectPriority.High,
                Budget = 172000, StartDate = referenceDate.AddMonths(-1).AddDays(-20),
                Deadline = referenceDate.AddMonths(3).AddDays(-5), ProjectManagerId = projectManager.Id
            }
        };

        foreach (var project in demoProjects)
        {
            var exists = await _context.Projects.AnyAsync(p => p.Name == project.Name);
            if (!exists)
            {
                _context.Projects.Add(project);
                projectsAdded++;
            }
        }

        await _context.SaveChangesAsync();

        var assignmentPlan = new Dictionary<string, (Employee Employee, ProjectRole Role, int EstimatedHours, decimal HourlyRate)[]>
        {
            [aiGovernanceProjectName] = new[]
            {
                (projectManager, ProjectRole.ProjectManager, 160, 170m),
                (techLead, ProjectRole.TechnicalLead, 260, 180m),
                (analyst, ProjectRole.BusinessAnalyst, 220, 145m),
                (devOps, ProjectRole.DevOpsEngineer, 120, 165m)
            },
            ["Instant Payments Fraud Radar"] = new[]
            {
                (projectManager, ProjectRole.ProjectManager, 180, 170m),
                (techLead, ProjectRole.TechnicalLead, 320, 180m),
                (riskAnalyst, ProjectRole.BusinessAnalyst, 260, 150m),
                (businessAnalyst, ProjectRole.Consultant, 120, 145m)
            },
            ["Operational Resilience Control Room"] = new[]
            {
                (projectManager, ProjectRole.ProjectManager, 140, 170m),
                (analyst, ProjectRole.BusinessAnalyst, 240, 145m),
                (techLead, ProjectRole.Developer, 260, 180m)
            },
            [regulatoryReportingProjectName] = new[]
            {
                (businessAnalyst, ProjectRole.ProjectManager, 120, 145m),
                (riskAnalyst, ProjectRole.BusinessAnalyst, 220, 150m),
                (devOps, ProjectRole.DevOpsEngineer, 90, 165m)
            },
            ["GenAI Knowledge Assistant for Service Desk"] = new[]
            {
                (projectManager, ProjectRole.ProjectManager, 110, 170m),
                (techLead, ProjectRole.TechnicalLead, 180, 180m),
                (analyst, ProjectRole.Consultant, 120, 145m)
            },
            ["Credit Risk Scoring API v2"] = new[]
            {
                (projectManager, ProjectRole.ProjectManager, 150, 170m),
                (techLead, ProjectRole.TechnicalLead, 300, 180m),
                (riskAnalyst, ProjectRole.BusinessAnalyst, 260, 150m),
                (devOps, ProjectRole.DevOpsEngineer, 100, 165m)
            }
        };

        foreach (var (projectName, assignments) in assignmentPlan)
        {
            var project = await _context.Projects.FirstAsync(p => p.Name == projectName);
            foreach (var assignment in assignments)
            {
                var exists = await _context.ProjectEmployees.AnyAsync(pe =>
                    pe.ProjectId == project.Id && pe.EmployeeId == assignment.Employee.Id);

                if (!exists)
                {
                    _context.ProjectEmployees.Add(new ProjectEmployee
                    {
                        ProjectId = project.Id,
                        EmployeeId = assignment.Employee.Id,
                        Role = assignment.Role,
                        AssignedDate = project.StartDate,
                        EstimatedHours = assignment.EstimatedHours,
                        ActualHours = Math.Min(assignment.EstimatedHours, (int)(assignment.EstimatedHours * 0.65)),
                        HourlyRate = assignment.HourlyRate
                    });
                    assignmentsAdded++;
                }
            }
        }

        await _context.SaveChangesAsync();

        return new DemoDataResult(employeesAdded, projectsAdded, assignmentsAdded);
    }
}

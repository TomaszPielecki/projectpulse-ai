using EmployeeManagementBlazor.Data;
using EmployeeManagementBlazor.Models;

namespace EmployeeManagementBlazor.Services;

public class ProjectSimulationService
{
    private readonly EmployeeDbContext _context;
    private readonly Random _random = new();

    private readonly string[] _projectTypes =
    {
        "System zarządzania", "Portal internetowy", "Aplikacja mobilna", "Platforma e-commerce",
        "System CRM", "Analityka danych", "System ERP", "Portal pracowniczy", "Aplikacja webowa",
        "System raportowania", "Platforma integracyjna", "System monitoringu"
    };

    private readonly string[] _clientNames =
    {
        "TechCorp", "InnovateLab", "DigitalSoft", "BusinessFlow", "DataVision", "CloudTech",
        "SmartSolutions", "FutureTech", "ProActive", "NextGen", "AlphaBeta", "GammaDelta"
    };

    private readonly string[] _projectDescriptions =
    {
        "Modernizacja istniejącego systemu z nowymi funkcjami",
        "Rozwój nowego rozwiązania od podstaw",
        "Integracja z systemami zewnętrznymi",
        "Optymalizacja procesów biznesowych",
        "Implementacja nowych technologii",
        "Migracja do chmury obliczeniowej",
        "Automatyzacja procesów manualnych",
        "Poprawa wydajności i bezpieczeństwa"
    };

    public ProjectSimulationService(EmployeeDbContext context)
    {
        _context = context;
    }

    public async Task<Project> GenerateRandomProjectAsync()
    {
        var employees = _context.Employees.Where(e =>
            e.Position == Position.ProjectManager || e.Position == Position.Manager).ToList();

        if (!employees.Any())
        {
            throw new InvalidOperationException("Brak dostępnych menedżerów projektów");
        }

        var projectType = _projectTypes[_random.Next(_projectTypes.Length)];
        var clientName = _clientNames[_random.Next(_clientNames.Length)];
        var description = _projectDescriptions[_random.Next(_projectDescriptions.Length)];

        var project = new Project
        {
            Name = $"{projectType} {clientName}",
            ClientName = clientName,
            Description = $"{projectType} - {description}",
            Status = GetRandomStatus(),
            Priority = GetRandomPriority(),
            Budget = _random.Next(20000, 150000),
            StartDate = DateTime.Now.AddDays(_random.Next(-90, 30)),
            Deadline = DateTime.Now.AddDays(_random.Next(30, 365)),
            ProjectManagerId = employees[_random.Next(employees.Count)].Id
        };

        // Jeśli projekt jest ukończony, ustaw datę zakończenia
        if (project.Status == ProjectStatus.Completed)
        {
            project.CompletionDate = project.StartDate.AddDays(_random.Next(30, 200));
        }

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return project;
    }

    public async Task<List<Project>> GenerateMultipleProjectsAsync(int count)
    {
        var projects = new List<Project>();

        for (int i = 0; i < count; i++)
        {
            var project = await GenerateRandomProjectAsync();
            projects.Add(project);
        }

        return projects;
    }

    private ProjectStatus GetRandomStatus()
    {
        var statuses = Enum.GetValues<ProjectStatus>();
        return statuses[_random.Next(statuses.Length)];
    }

    private ProjectPriority GetRandomPriority()
    {
        var priorities = Enum.GetValues<ProjectPriority>();
        return priorities[_random.Next(priorities.Length)];
    }

    public async Task<Dictionary<string, object>> GetProjectStatisticsAsync()
    {
        var projects = _context.Projects.ToList();

        return new Dictionary<string, object>
        {
            ["TotalProjects"] = projects.Count,
            ["ActiveProjects"] = projects.Count(p => p.Status == ProjectStatus.InProgress),
            ["CompletedProjects"] = projects.Count(p => p.Status == ProjectStatus.Completed),
            ["TotalBudget"] = projects.Sum(p => p.Budget),
            ["AverageBudget"] = projects.Any() ? projects.Average(p => p.Budget) : 0,
            ["ProjectsByStatus"] = projects.GroupBy(p => p.Status)
                .ToDictionary(g => g.Key.ToString(), g => g.Count()),
            ["ProjectsByPriority"] = projects.GroupBy(p => p.Priority)
                .ToDictionary(g => g.Key.ToString(), g => g.Count())
        };
    }
}

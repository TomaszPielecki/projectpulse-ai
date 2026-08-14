using EmployeeManagementBlazor.Models;
using EmployeeManagementBlazor.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementBlazor.Services
{
    public interface IProjectService
    {
        Task<List<Project>> GetProjectsAsync();
        Task<Project?> GetProjectAsync(int id);
        Task<Project> CreateProjectAsync(Project project);
        Task<Project> UpdateProjectAsync(int id, Project project);
        Task DeleteProjectAsync(int id);
        Task<object> GetDashboardDataAsync();
        Task<object> GetProjectSimulationAsync(int projectId, int months);
        Task<object> GetEarningsForecastAsync(int employeeId, int months);
        Task<object> GetTeamEfficiencyAsync();
        Task<object> GetBudgetAlertsAsync();
    }

    public class ProjectService : IProjectService
    {
        private readonly EmployeeDbContext _context;

        public ProjectService(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<List<Project>> GetProjectsAsync()
        {
            try
            {
                return await _context.Projects
                    .Include(p => p.ProjectManager)
                    .Include(p => p.ProjectEmployees)
                        .ThenInclude(pe => pe.Employee)
                    .Include(p => p.Tasks)
                    .Include(p => p.Reports)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching projects: {ex.Message}");
                return new List<Project>();
            }
        }

        public async Task<Project?> GetProjectAsync(int id)
        {
            try
            {
                return await _context.Projects
                    .Include(p => p.ProjectManager)
                    .Include(p => p.ProjectEmployees)
                        .ThenInclude(pe => pe.Employee)
                    .Include(p => p.Tasks)
                    .Include(p => p.Reports)
                    .FirstOrDefaultAsync(p => p.Id == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching project {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<Project> CreateProjectAsync(Project project)
        {
            try
            {
                // Set default values
                project.Priority = ProjectPriority.Medium;

                // Add to context
                _context.Projects.Add(project);
                await _context.SaveChangesAsync();

                // Return with navigation properties loaded
                return await GetProjectAsync(project.Id) ?? project;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating project: {ex.Message}");
                throw;
            }
        }

        public async Task<Project> UpdateProjectAsync(int id, Project project)
        {
            try
            {
                var existingProject = await _context.Projects.FindAsync(id);
                if (existingProject == null)
                {
                    throw new ArgumentException($"Project with ID {id} not found");
                }

                // Update properties
                existingProject.Name = project.Name;
                existingProject.Description = project.Description;
                existingProject.ClientName = project.ClientName;
                existingProject.Status = project.Status;
                existingProject.Budget = project.Budget;
                existingProject.StartDate = project.StartDate;
                existingProject.Deadline = project.Deadline;
                existingProject.ProjectManagerId = project.ProjectManagerId;

                if (project.Status == ProjectStatus.Completed && existingProject.CompletionDate == null)
                {
                    existingProject.CompletionDate = DateTime.Now;
                }

                await _context.SaveChangesAsync();

                // Return updated project with navigation properties
                return await GetProjectAsync(id) ?? existingProject;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating project {id}: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteProjectAsync(int id)
        {
            try
            {
                var project = await _context.Projects.FindAsync(id);
                if (project != null)
                {
                    _context.Projects.Remove(project);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting project {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<object> GetDashboardDataAsync()
        {
            try
            {
                var projects = await _context.Projects.ToListAsync();
                var employees = await _context.Employees.ToListAsync();

                return new
                {
                    TotalProjects = projects.Count,
                    ActiveProjects = projects.Count(p => p.Status == ProjectStatus.InProgress),
                    CompletedProjects = projects.Count(p => p.Status == ProjectStatus.Completed),
                    TotalBudget = projects.Sum(p => p.Budget),
                    TotalEmployees = employees.Count,
                    ProjectsByStatus = projects.GroupBy(p => p.Status)
                        .ToDictionary(g => g.Key.ToString(), g => g.Count())
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching dashboard data: {ex.Message}");
                return new object();
            }
        }

        public async Task<object> GetProjectSimulationAsync(int projectId, int months)
        {
            try
            {
                var project = await GetProjectAsync(projectId);
                if (project == null) return new object();

                // Mock simulation data
                var monthlyData = new List<object>();
                for (int i = 1; i <= months; i++)
                {
                    monthlyData.Add(new
                    {
                        Month = i,
                        Progress = Math.Min(100, (i * 100.0 / months)),
                        BudgetUsed = Math.Min(project.Budget, (decimal)(project.Budget * i / months)),
                        EmployeesAssigned = project.ProjectEmployees?.Count ?? 0,
                        TasksCompleted = (int)(i * 10 / months)
                    });
                }

                return new
                {
                    ProjectId = projectId,
                    ProjectName = project.Name,
                    TotalMonths = months,
                    MonthlyData = monthlyData
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating project simulation: {ex.Message}");
                return new object();
            }
        }

        public async Task<object> GetEarningsForecastAsync(int employeeId, int months)
        {
            try
            {
                var employee = await _context.Employees.FindAsync(employeeId);
                if (employee == null) return new object();

                var monthlyEarnings = new List<object>();
                for (int i = 1; i <= months; i++)
                {
                    monthlyEarnings.Add(new
                    {
                        Month = i,
                        BaseSalary = employee.Salary,
                        Bonus = employee.Salary * 0.1m, // 10% bonus simulation
                        Total = employee.Salary + (employee.Salary * 0.1m)
                    });
                }

                return new
                {
                    EmployeeId = employeeId,
                    EmployeeName = $"{employee.FirstName} {employee.LastName}",
                    MonthlyData = monthlyEarnings,
                    TotalEarnings = monthlyEarnings.Count * (employee.Salary + (employee.Salary * 0.1m))
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating earnings forecast: {ex.Message}");
                return new object();
            }
        }

        public async Task<object> GetTeamEfficiencyAsync()
        {
            try
            {
                var projects = await _context.Projects
                    .Include(p => p.ProjectEmployees)
                    .ToListAsync();

                var efficiencyData = projects.Select(p => new
                {
                    ProjectName = p.Name,
                    TeamSize = p.ProjectEmployees?.Count ?? 0,
                    Progress = p.Status == ProjectStatus.Completed ? 100 :
                              p.Status == ProjectStatus.InProgress ? 65 :
                              p.Status == ProjectStatus.Planning ? 15 : 0,
                    Efficiency = Random.Shared.Next(70, 95) // Mock efficiency data
                }).ToList();

                return new
                {
                    OverallEfficiency = efficiencyData.Any() ? efficiencyData.Average(e => e.Efficiency) : 0,
                    ProjectData = efficiencyData
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error calculating team efficiency: {ex.Message}");
                return new object();
            }
        }

        public async Task<object> GetBudgetAlertsAsync()
        {
            try
            {
                var projects = await _context.Projects.ToListAsync();
                var alerts = new List<object>();

                foreach (var project in projects)
                {
                    // Mock budget usage calculation
                    var budgetUsed = project.Budget * 0.75m; // Simulate 75% usage
                    var budgetUsagePercent = (budgetUsed / project.Budget) * 100;

                    if (budgetUsagePercent > 80)
                    {
                        alerts.Add(new
                        {
                            ProjectId = project.Id,
                            ProjectName = project.Name,
                            BudgetUsagePercent = budgetUsagePercent,
                            AlertLevel = budgetUsagePercent > 90 ? "Critical" : "Warning",
                            Message = $"Project '{project.Name}' has used {budgetUsagePercent:F1}% of budget"
                        });
                    }
                }

                return new
                {
                    TotalAlerts = alerts.Count,
                    Alerts = alerts
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching budget alerts: {ex.Message}");
                return new object();
            }
        }
    }
}

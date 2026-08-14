using EmployeeManagementBlazor.Models;
using EmployeeManagementBlazor.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementBlazor.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetEmployeesAsync();
        Task<List<Employee>> GetAllEmployeesAsync();
        Task<Employee?> GetEmployeeAsync(int id);
        Task<Employee> CreateEmployeeAsync(Employee employee);
        Task<Employee> UpdateEmployeeAsync(Employee employee);
        Task DeleteEmployeeAsync(int id);
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly EmployeeDbContext _context;

        public EmployeeService(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetEmployeesAsync()
        {
            try
            {
                return await _context.Employees
                    .Include(e => e.ProjectAssignments)
                        .ThenInclude(pa => pa.Project)
                    .Include(e => e.PerformanceReviews)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching employees: {ex.Message}");
                return new List<Employee>();
            }
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await GetEmployeesAsync();
        }

        public async Task<Employee?> GetEmployeeAsync(int id)
        {
            try
            {
                return await _context.Employees
                    .Include(e => e.ProjectAssignments)
                        .ThenInclude(pa => pa.Project)
                    .Include(e => e.PerformanceReviews)
                    .FirstOrDefaultAsync(e => e.Id == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching employee {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<Employee> CreateEmployeeAsync(Employee employee)
        {
            try
            {
                // Set default values
                employee.HireDate = employee.HireDate == default ? DateTime.Today : employee.HireDate;

                // Check for unique email
                var existingEmployee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.Email == employee.Email);
                if (existingEmployee != null)
                {
                    throw new InvalidOperationException($"Employee with email {employee.Email} already exists");
                }

                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();

                return await GetEmployeeAsync(employee.Id) ?? employee;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating employee: {ex.Message}");
                throw;
            }
        }

        public async Task<Employee> UpdateEmployeeAsync(Employee employee)
        {
            try
            {
                var existingEmployee = await _context.Employees.FindAsync(employee.Id);
                if (existingEmployee == null)
                {
                    throw new ArgumentException($"Employee with ID {employee.Id} not found");
                }

                // Check for unique email (excluding current employee)
                var emailConflict = await _context.Employees
                    .AnyAsync(e => e.Email == employee.Email && e.Id != employee.Id);
                if (emailConflict)
                {
                    throw new InvalidOperationException($"Another employee with email {employee.Email} already exists");
                }

                // Update properties
                existingEmployee.FirstName = employee.FirstName;
                existingEmployee.LastName = employee.LastName;
                existingEmployee.Email = employee.Email;
                existingEmployee.PhoneNumber = employee.PhoneNumber;
                existingEmployee.Department = employee.Department;
                existingEmployee.Position = employee.Position;
                existingEmployee.EmploymentType = employee.EmploymentType;
                existingEmployee.Salary = employee.Salary;
                existingEmployee.HireDate = employee.HireDate;
                existingEmployee.TerminationDate = employee.TerminationDate;

                await _context.SaveChangesAsync();

                return await GetEmployeeAsync(employee.Id) ?? existingEmployee;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating employee {employee.Id}: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            try
            {
                var employee = await _context.Employees
                    .Include(e => e.ProjectAssignments)
                    .Include(e => e.PerformanceReviews)
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (employee != null)
                {
                    var hasManagedProjects = await _context.Projects.AnyAsync(p => p.ProjectManagerId == id);
                    var hasAssignedTasks = await _context.Tasks.AnyAsync(t => t.AssignedToId == id);
                    var hasCreatedReports = await _context.Reports.AnyAsync(r => r.CreatedById == id || r.EmployeeId == id);
                    var hasReviewsAsReviewer = await _context.PerformanceReviews.AnyAsync(r => r.ReviewedById == id);
                    var hasDependencies = hasManagedProjects ||
                                          hasAssignedTasks ||
                                          hasCreatedReports ||
                                          hasReviewsAsReviewer ||
                                          employee.ProjectAssignments.Any() ||
                                          employee.PerformanceReviews.Any();

                    if (hasDependencies)
                    {
                        employee.TerminationDate ??= DateTime.Today;

                        foreach (var assignment in employee.ProjectAssignments.Where(pa => pa.UnassignedDate == null))
                        {
                            assignment.UnassignedDate = DateTime.Today;
                        }
                    }
                    else
                    {
                        _context.Employees.Remove(employee);
                    }

                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting employee {id}: {ex.Message}");
                throw;
            }
        }
    }
}

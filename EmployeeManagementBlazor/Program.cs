using EmployeeManagementBlazor.Components;
using EmployeeManagementBlazor.Data;
using EmployeeManagementBlazor.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Load the static web assets manifest when the app is started from a Release
// build without publishing first (for example, for local portfolio previews).
builder.WebHost.UseStaticWebAssets();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Database configuration
builder.Services.AddDbContext<EmployeeDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ??
                     "Data Source=employee_management.db"));

// Register services
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ProjectSimulationService>();
builder.Services.AddScoped<ProjectRiskScoringService>();
builder.Services.AddScoped<BankingDemoDataService>();

var app = builder.Build();

// Create database and apply migrations
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<EmployeeDbContext>();
    try
    {
        context.Database.EnsureCreated();

        // Seed some sample data if empty
        if (!context.Employees.Any())
        {
            SeedDatabase(context);
        }
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred creating the database.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await app.RunAsync();

static void SeedDatabase(EmployeeDbContext context)
{
    // Sample employees - 10 pracowników
    var employees = new[]
    {
        new EmployeeManagementBlazor.Models.Employee
        {
            FirstName = "Jan", LastName = "Kowalski", Email = "jan.kowalski@firma.pl",
            Department = EmployeeManagementBlazor.Models.Department.IT,
            Position = EmployeeManagementBlazor.Models.Position.SeniorDeveloper,
            EmploymentType = EmployeeManagementBlazor.Models.EmploymentType.FullTime,
            Salary = 8500, HireDate = DateTime.Now.AddYears(-2)
        },
        new EmployeeManagementBlazor.Models.Employee
        {
            FirstName = "Anna", LastName = "Nowak", Email = "anna.nowak@firma.pl",
            Department = EmployeeManagementBlazor.Models.Department.HR,
            Position = EmployeeManagementBlazor.Models.Position.Manager,
            EmploymentType = EmployeeManagementBlazor.Models.EmploymentType.FullTime,
            Salary = 9200, HireDate = DateTime.Now.AddYears(-3)
        },
        new EmployeeManagementBlazor.Models.Employee
        {
            FirstName = "Piotr", LastName = "Wiśniewski", Email = "piotr.wisniewski@firma.pl",
            Department = EmployeeManagementBlazor.Models.Department.Finance,
            Position = EmployeeManagementBlazor.Models.Position.Developer,
            EmploymentType = EmployeeManagementBlazor.Models.EmploymentType.FullTime,
            Salary = 6800, HireDate = DateTime.Now.AddYears(-1)
        },
        new EmployeeManagementBlazor.Models.Employee
        {
            FirstName = "Maria", LastName = "Kowalczyk", Email = "maria.kowalczyk@firma.pl",
            Department = EmployeeManagementBlazor.Models.Department.IT,
            Position = EmployeeManagementBlazor.Models.Position.ProjectManager,
            EmploymentType = EmployeeManagementBlazor.Models.EmploymentType.FullTime,
            Salary = 11000, HireDate = DateTime.Now.AddYears(-4)
        },
        new EmployeeManagementBlazor.Models.Employee
        {
            FirstName = "Tomasz", LastName = "Zieliński", Email = "tomasz.zielinski@firma.pl",
            Department = EmployeeManagementBlazor.Models.Department.Marketing,
            Position = EmployeeManagementBlazor.Models.Position.JuniorDeveloper,
            EmploymentType = EmployeeManagementBlazor.Models.EmploymentType.PartTime,
            Salary = 4500, HireDate = DateTime.Now.AddMonths(-6)
        },
        new EmployeeManagementBlazor.Models.Employee
        {
            FirstName = "Katarzyna", LastName = "Dąbrowska", Email = "katarzyna.dabrowska@firma.pl",
            Department = EmployeeManagementBlazor.Models.Department.Sales,
            Position = EmployeeManagementBlazor.Models.Position.SalesRepresentative,
            EmploymentType = EmployeeManagementBlazor.Models.EmploymentType.FullTime,
            Salary = 5800, HireDate = DateTime.Now.AddMonths(-8)
        },
        new EmployeeManagementBlazor.Models.Employee
        {
            FirstName = "Michał", LastName = "Wójcik", Email = "michal.wojcik@firma.pl",
            Department = EmployeeManagementBlazor.Models.Department.IT,
            Position = EmployeeManagementBlazor.Models.Position.Developer,
            EmploymentType = EmployeeManagementBlazor.Models.EmploymentType.FullTime,
            Salary = 7200, HireDate = DateTime.Now.AddMonths(-10)
        },
        new EmployeeManagementBlazor.Models.Employee
        {
            FirstName = "Magdalena", LastName = "Szymańska", Email = "magdalena.szymanska@firma.pl",
            Department = EmployeeManagementBlazor.Models.Department.HR,
            Position = EmployeeManagementBlazor.Models.Position.Manager,
            EmploymentType = EmployeeManagementBlazor.Models.EmploymentType.FullTime,
            Salary = 8800, HireDate = DateTime.Now.AddMonths(-14)
        },
        new EmployeeManagementBlazor.Models.Employee
        {
            FirstName = "Łukasz", LastName = "Jankowski", Email = "lukasz.jankowski@firma.pl",
            Department = EmployeeManagementBlazor.Models.Department.Finance,
            Position = EmployeeManagementBlazor.Models.Position.SeniorDeveloper,
            EmploymentType = EmployeeManagementBlazor.Models.EmploymentType.FullTime,
            Salary = 9500, HireDate = DateTime.Now.AddMonths(-5)
        },
        new EmployeeManagementBlazor.Models.Employee
        {
            FirstName = "Agnieszka", LastName = "Kaczmarek", Email = "agnieszka.kaczmarek@firma.pl",
            Department = EmployeeManagementBlazor.Models.Department.Marketing,
            Position = EmployeeManagementBlazor.Models.Position.ProjectManager,
            EmploymentType = EmployeeManagementBlazor.Models.EmploymentType.FullTime,
            Salary = 10500, HireDate = DateTime.Now.AddMonths(-3)
        }
    };

    context.Employees.AddRange(employees);
    context.SaveChanges();

    // Sample projects - 10 projektów
    var projects = new[]
    {
        new EmployeeManagementBlazor.Models.Project
        {
            Name = "System HR", ClientName = "Firma ABC",
            Description = "Modernizacja systemu zarządzania zasobami ludzkimi",
            Status = EmployeeManagementBlazor.Models.ProjectStatus.InProgress,
            Priority = EmployeeManagementBlazor.Models.ProjectPriority.High,
            Budget = 50000, StartDate = DateTime.Now.AddMonths(-3),
            Deadline = DateTime.Now.AddMonths(2),
            ProjectManagerId = employees[3].Id
        },
        new EmployeeManagementBlazor.Models.Project
        {
            Name = "Portal Klienta", ClientName = "Firma XYZ",
            Description = "Nowy portal internetowy dla klientów",
            Status = EmployeeManagementBlazor.Models.ProjectStatus.Planning,
            Priority = EmployeeManagementBlazor.Models.ProjectPriority.Medium,
            Budget = 35000, StartDate = DateTime.Now.AddDays(10),
            Deadline = DateTime.Now.AddMonths(4),
            ProjectManagerId = employees[1].Id
        },
        new EmployeeManagementBlazor.Models.Project
        {
            Name = "Aplikacja Mobilna", ClientName = "StartupTech",
            Description = "Aplikacja mobilna do zarządzania zadaniami",
            Status = EmployeeManagementBlazor.Models.ProjectStatus.InProgress,
            Priority = EmployeeManagementBlazor.Models.ProjectPriority.High,
            Budget = 75000, StartDate = DateTime.Now.AddMonths(-2),
            Deadline = DateTime.Now.AddMonths(3),
            ProjectManagerId = employees[9].Id
        },
        new EmployeeManagementBlazor.Models.Project
        {
            Name = "E-commerce Platform", ClientName = "ShopMaster",
            Description = "Platforma e-commerce z zaawansowanymi funkcjami",
            Status = EmployeeManagementBlazor.Models.ProjectStatus.Completed,
            Priority = EmployeeManagementBlazor.Models.ProjectPriority.High,
            Budget = 120000, StartDate = DateTime.Now.AddMonths(-8),
            Deadline = DateTime.Now.AddMonths(-1),
            CompletionDate = DateTime.Now.AddMonths(-1),
            ProjectManagerId = employees[3].Id
        },
        new EmployeeManagementBlazor.Models.Project
        {
            Name = "System CRM", ClientName = "BigCorp",
            Description = "Dostosowanie systemu CRM do potrzeb klienta",
            Status = EmployeeManagementBlazor.Models.ProjectStatus.OnHold,
            Priority = EmployeeManagementBlazor.Models.ProjectPriority.Low,
            Budget = 25000, StartDate = DateTime.Now.AddMonths(-1),
            Deadline = DateTime.Now.AddMonths(6),
            ProjectManagerId = employees[7].Id
        },
        new EmployeeManagementBlazor.Models.Project
        {
            Name = "Analityka Danych", ClientName = "DataCorp",
            Description = "System analityki i raportowania danych biznesowych",
            Status = EmployeeManagementBlazor.Models.ProjectStatus.Planning,
            Priority = EmployeeManagementBlazor.Models.ProjectPriority.Medium,
            Budget = 60000, StartDate = DateTime.Now.AddDays(20),
            Deadline = DateTime.Now.AddMonths(5),
            ProjectManagerId = employees[3].Id
        },
        new EmployeeManagementBlazor.Models.Project
        {
            Name = "System ERP", ClientName = "ManufacturePro",
            Description = "Kompleksowy system planowania zasobów przedsiębiorstwa",
            Status = EmployeeManagementBlazor.Models.ProjectStatus.InProgress,
            Priority = EmployeeManagementBlazor.Models.ProjectPriority.High,
            Budget = 180000, StartDate = DateTime.Now.AddMonths(-4),
            Deadline = DateTime.Now.AddMonths(8),
            ProjectManagerId = employees[9].Id
        },
        new EmployeeManagementBlazor.Models.Project
        {
            Name = "Portal Pracowniczy", ClientName = "OfficeSpace",
            Description = "Wewnętrzny portal dla pracowników z modułami HR",
            Status = EmployeeManagementBlazor.Models.ProjectStatus.InProgress,
            Priority = EmployeeManagementBlazor.Models.ProjectPriority.Medium,
            Budget = 42000, StartDate = DateTime.Now.AddMonths(-1),
            Deadline = DateTime.Now.AddMonths(3),
            ProjectManagerId = employees[1].Id
        },
        new EmployeeManagementBlazor.Models.Project
        {
            Name = "System Bookingowy", ClientName = "HotelChain",
            Description = "Online system rezerwacji dla sieci hoteli",
            Status = EmployeeManagementBlazor.Models.ProjectStatus.Completed,
            Priority = EmployeeManagementBlazor.Models.ProjectPriority.Medium,
            Budget = 85000, StartDate = DateTime.Now.AddMonths(-6),
            Deadline = DateTime.Now.AddMonths(-2),
            CompletionDate = DateTime.Now.AddMonths(-2),
            ProjectManagerId = employees[7].Id
        },
        new EmployeeManagementBlazor.Models.Project
        {
            Name = "Blockchain Wallet", ClientName = "CryptoStart",
            Description = "Bezpieczny portfel kryptowalutowy z wymianą",
            Status = EmployeeManagementBlazor.Models.ProjectStatus.Planning,
            Priority = EmployeeManagementBlazor.Models.ProjectPriority.High,
            Budget = 95000, StartDate = DateTime.Now.AddDays(30),
            Deadline = DateTime.Now.AddMonths(6),
            ProjectManagerId = employees[9].Id
        }
    };

    context.Projects.AddRange(projects);
    context.SaveChanges();
}

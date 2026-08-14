using EmployeeManagementBlazor.Models;

namespace EmployeeManagementBlazor.Services;

public enum RiskLevel
{
    Low,
    Medium,
    High,
    Critical
}

public sealed record ProjectRiskFactor(
    string Name,
    int Points,
    string Explanation);

public sealed record ProjectRiskAssessment(
    int ProjectId,
    string ProjectName,
    string ClientName,
    int Score,
    RiskLevel Level,
    string ExecutiveSummary,
    IReadOnlyList<ProjectRiskFactor> Factors,
    IReadOnlyList<string> RecommendedActions);

public class ProjectRiskScoringService
{
    public ProjectRiskAssessment Assess(Project project)
    {
        var factors = new List<ProjectRiskFactor>();
        var actions = new List<string>();
        var today = DateTime.Today;

        var daysToDeadline = (project.Deadline.Date - today).TotalDays;
        var projectDuration = Math.Max((project.Deadline.Date - project.StartDate.Date).TotalDays, 1);
        var elapsed = Math.Clamp((today - project.StartDate.Date).TotalDays / projectDuration, 0, 1);

        if (project.Status == ProjectStatus.Delayed)
        {
            factors.Add(new("Status opóźniony", 30, "Projekt jest oznaczony jako opóźniony, więc wymaga natychmiastowej kontroli."));
            actions.Add("Zorganizuj krótki przegląd ryzyka z project managerem i właścicielem biznesowym.");
        }
        else if (project.Status == ProjectStatus.OnHold)
        {
            factors.Add(new("Projekt wstrzymany", 20, "Wstrzymanie projektu zwiększa ryzyko kosztowe i terminowe."));
            actions.Add("Ustal warunki odmrożenia projektu oraz datę następnej decyzji.");
        }
        else if (project.Status == ProjectStatus.Planning && daysToDeadline < 45)
        {
            factors.Add(new("Krótki termin przy statusie planowania", 18, "Projekt nadal jest w planowaniu, mimo że termin jest blisko."));
            actions.Add("Zweryfikuj, czy zakres MVP jest realistyczny wobec terminu.");
        }

        if (daysToDeadline < 0 && project.Status != ProjectStatus.Completed)
        {
            factors.Add(new("Przekroczony deadline", 35, $"Termin minął {Math.Abs((int)daysToDeadline)} dni temu."));
            actions.Add("Przygotuj plan naprawczy: nowy termin, ograniczenie zakresu albo dodatkowe zasoby.");
        }
        else if (daysToDeadline <= 14 && project.Status != ProjectStatus.Completed)
        {
            factors.Add(new("Bardzo bliski deadline", 22, $"Do terminu pozostało {Math.Max((int)daysToDeadline, 0)} dni."));
            actions.Add("Codziennie monitoruj blokery i zadania krytyczne do zakończenia.");
        }
        else if (daysToDeadline <= 30 && project.Status == ProjectStatus.InProgress)
        {
            factors.Add(new("Nadchodzący deadline", 12, $"Do terminu pozostało {(int)daysToDeadline} dni."));
        }

        if (project.Priority == ProjectPriority.Urgent)
        {
            factors.Add(new("Priorytet urgent", 15, "Najwyższy priorytet zwykle oznacza presję czasu, większą ekspozycję biznesową albo zależności regulacyjne."));
            actions.Add("Wyznacz jawnego właściciela decyzji i eskalacji.");
        }
        else if (project.Priority == ProjectPriority.High)
        {
            factors.Add(new("Wysoki priorytet", 8, "Projekt ma wysoki priorytet biznesowy."));
        }

        if (project.Budget >= 150_000)
        {
            factors.Add(new("Duży budżet", 12, "Wysoki budżet zwiększa ekspozycję finansową projektu."));
            actions.Add("Dodaj alert przekroczenia budżetu i cotygodniową kontrolę burn-rate.");
        }
        else if (project.Budget >= 75_000)
        {
            factors.Add(new("Średnio-wysoki budżet", 6, "Budżet jest wystarczająco duży, by wymagać monitoringu kosztów."));
        }

        if (project.ProjectManagerId <= 0)
        {
            factors.Add(new("Brak project managera", 18, "Projekt bez przypisanego managera ma niejasną odpowiedzialność operacyjną."));
            actions.Add("Przypisz project managera przed rozpoczęciem realizacji.");
        }

        var teamSize = project.ProjectEmployees?.Count(pe => pe.IsActive) ?? 0;
        if (teamSize == 0 && project.Status == ProjectStatus.InProgress)
        {
            factors.Add(new("Brak aktywnego zespołu", 20, "Projekt jest aktywny, ale nie ma przypisanych aktywnych osób."));
            actions.Add("Uzupełnij skład zespołu i przypisz role projektowe.");
        }
        else if (teamSize > 8)
        {
            factors.Add(new("Duży zespół", 7, "Większy zespół zwiększa koszt koordynacji i ryzyko komunikacyjne."));
        }

        if (elapsed > 0.7 && project.Status == ProjectStatus.Planning)
        {
            factors.Add(new("Upływ czasu bez realizacji", 15, "Większość planowanego czasu projektu już minęła, a status nadal wskazuje planowanie."));
            actions.Add("Zdecyduj, czy projekt startuje, zmienia zakres, czy zostaje zamknięty.");
        }

        if (project.Status == ProjectStatus.Completed)
        {
            factors.Add(new("Projekt zakończony", -20, "Zakończone projekty mają niższe ryzyko operacyjne."));
        }

        var score = Math.Clamp(factors.Sum(f => f.Points), 0, 100);
        var level = score switch
        {
            >= 75 => RiskLevel.Critical,
            >= 50 => RiskLevel.High,
            >= 25 => RiskLevel.Medium,
            _ => RiskLevel.Low
        };

        if (actions.Count == 0)
        {
            actions.Add("Utrzymaj standardowy monitoring statusu, terminu i budżetu.");
            actions.Add("Aktualizuj dane projektu, aby scoring pozostał wiarygodny.");
        }

        var summary = BuildExecutiveSummary(project, score, level, factors);

        return new ProjectRiskAssessment(
            project.Id,
            project.Name,
            project.ClientName,
            score,
            level,
            summary,
            factors.OrderByDescending(f => f.Points).ToList(),
            actions.Distinct().ToList());
    }

    public IReadOnlyList<ProjectRiskAssessment> AssessMany(IEnumerable<Project> projects)
    {
        return projects
            .Select(Assess)
            .OrderByDescending(a => a.Score)
            .ThenBy(a => a.ProjectName)
            .ToList();
    }

    private static string BuildExecutiveSummary(Project project, int score, RiskLevel level, IReadOnlyList<ProjectRiskFactor> factors)
    {
        var topFactor = factors.Where(f => f.Points > 0).OrderByDescending(f => f.Points).FirstOrDefault();
        var levelText = level switch
        {
            RiskLevel.Critical => "krytyczne",
            RiskLevel.High => "wysokie",
            RiskLevel.Medium => "średnie",
            _ => "niskie"
        };

        if (topFactor is null)
        {
            return $"Projekt „{project.Name}” ma {levelText} ryzyko operacyjne ({score}/100). Brak istotnych czynników alarmowych w aktualnych danych.";
        }

        return $"Projekt „{project.Name}” ma {levelText} ryzyko operacyjne ({score}/100). Główny czynnik: {topFactor.Name.ToLowerInvariant()} — {topFactor.Explanation}";
    }
}

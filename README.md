# ProjectPulse AI

AI-powered workforce, project analytics and risk dashboard zbudowany w Blazor Server i .NET 9. Aplikacja łączy zarządzanie pracownikami i projektami z analityką operacyjną oraz audytowalnym scoringiem ryzyka — jako portfolio pod role C#/.NET Developer w środowisku finansowym, bankowym lub data/AI-oriented.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet)
![Blazor](https://img.shields.io/badge/Blazor-Server-512BD4?style=for-the-badge&logo=blazor)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite)
![AI Ready](https://img.shields.io/badge/AI-Ready-8B4513?style=for-the-badge)

## Podgląd aplikacji

### Dashboard

Podsumowanie najważniejszych KPI, budżetu oraz szybkich akcji operacyjnych.

![ProjectPulse AI — dashboard](docs/screenshots/dashboard.png)

### Pracownicy

Lista pracowników z danymi organizacyjnymi i akcjami zarządzania.

![ProjectPulse AI — pracownicy](docs/screenshots/employees.png)

### Dodawanie pracownika

Formularz rejestracji pracownika z walidacją danych.

![ProjectPulse AI — dodawanie pracownika](docs/screenshots/employee-create.png)

### Zarządzanie projektami

Portfolio projektów, statusy, budżety, terminy i przypisani kierownicy.

![ProjectPulse AI — projekty](docs/screenshots/projects.png)

### Symulacja projektów

Generator danych projektowych do testów i prezentacji aplikacji.

![ProjectPulse AI — symulacja projektów](docs/screenshots/simulation.png)

### Analityka

Dashboard analityczny zespołów, wynagrodzeń i realizowanych projektów.

![ProjectPulse AI — analityka](docs/screenshots/analytics.png)

### AI Risk Advisor

Audytowalny scoring ryzyka wraz z czynnikami i rekomendacjami managerskimi.

![ProjectPulse AI — risk advisor](docs/screenshots/risk-advisor.png)

### Raporty

Centrum raportów operacyjnych i managerskich.

![ProjectPulse AI — raporty](docs/screenshots/reports.png)

## 🎯 Cel projektu

Projekt pokazuje, jak aplikacja biznesowa w C# może wspierać decyzje managerskie:

- kontrola statusu projektów,
- monitoring budżetów i terminów,
- analiza zespołów i wynagrodzeń,
- raportowanie operacyjne,
- scoring ryzyka projektów,
- przygotowanie pod integrację z OpenAI/Azure OpenAI.

To nie jest tylko CRUD — kierunek rozwoju projektu to mini system decyzyjny dla zespołów operacyjnych/finansowych.

## 🚀 Najważniejsze funkcje

### 👥 Pracownicy

- CRUD pracowników,
- działy, stanowiska i typy zatrudnienia,
- walidacja podstawowych danych,
- relacje z projektami i ocenami pracowniczymi.

### 🚀 Projekty

- CRUD projektów,
- statusy, priorytety, budżety i terminy,
- przypisywanie project managera,
- relacje z zadaniami, raportami i zespołem projektowym.

### 🤖 AI Risk Advisor

- scoring ryzyka projektów w skali 0-100,
- poziomy ryzyka: niskie, średnie, wysokie, krytyczne,
- czynniki ryzyka: deadline, status, priorytet, budżet, przypisany manager, skład zespołu,
- rekomendacje managerskie generowane na podstawie reguł biznesowych,
- architektura gotowa do rozszerzenia o OpenAI/Azure OpenAI jako warstwę generowania raportu językiem naturalnym.

### 📊 Analityka i raporty

- dashboard KPI,
- rozkład pracowników według działów,
- analiza wynagrodzeń,
- statusy projektów,
- centrum raportów jako baza pod eksport PDF/Excel.

### 🎲 Symulacja danych

- generator losowych projektów,
- realistyczne dane testowe,
- szybkie budowanie danych demo do prezentacji.

## 🛠️ Technologie

- **Backend/UI**: .NET 9, ASP.NET Core, Blazor Server
- **Dane**: SQLite, Entity Framework Core
- **Frontend**: Razor Components, Bootstrap, custom CSS
- **Logika biznesowa**: serwisy aplikacyjne, osobny moduł scoringu ryzyka

## 📂 Struktura projektu

```text
EmployeeManagementBlazor/
├── Components/
│   ├── Layout/
│   └── Pages/
│       ├── Analytics.razor
│       ├── Reports.razor
│       └── RiskAdvisor.razor
├── Data/
│   └── EmployeeDbContext.cs
├── Models/
│   ├── Employee.cs
│   ├── Project.cs
│   └── WorkTask.cs
├── Services/
│   ├── EmployeeService.cs
│   ├── ProjectService.cs
│   ├── ProjectSimulationService.cs
│   └── ProjectRiskScoringService.cs
└── Program.cs
```

## 🚀 Szybki start

### Wymagania

- .NET 9 SDK
- Visual Studio 2022, Rider albo VS Code

### Uruchomienie

```bash
dotnet restore
dotnet run --project EmployeeManagementBlazor
```

Domyślnie aplikacja tworzy lokalną bazę SQLite `employee_management.db` i seeduje przykładowe dane, jeśli baza jest pusta.

## 🧠 Jak działa scoring ryzyka

Moduł `ProjectRiskScoringService` analizuje projekt i nadaje punkty za czynniki takie jak:

- przekroczony lub bliski deadline,
- status `Delayed` albo `OnHold`,
- wysoki priorytet,
- duży budżet,
- brak project managera,
- brak aktywnego zespołu przy projekcie w realizacji.

Wynik jest następnie mapowany na poziom ryzyka:

- `0-24`: niskie,
- `25-49`: średnie,
- `50-74`: wysokie,
- `75-100`: krytyczne.

To podejście jest celowo audytowalne — w środowisku bankowym łatwiej wyjaśnić decyzję regułowego scoringu niż czarną skrzynkę.

## 🔮 Roadmapa pod mocniejsze portfolio

- [x] Moduł scoringu ryzyka projektów
- [x] Strona AI Risk Advisor
- [ ] REST API dla dashboardu, projektów i risk scoringu
- [ ] Eksport raportów do PDF/Excel
- [ ] Testy jednostkowe dla scoringu i serwisów
- [ ] Role i autoryzacja: Admin, Manager, Analyst
- [ ] Audit log zmian krytycznych danych
- [ ] Dockerfile i docker-compose
- [ ] Integracja z OpenAI/Azure OpenAI do generowania executive summary
- [ ] Migracja z `EnsureCreated` na migracje EF Core

## 👨‍💻 Autor

Tomasz — projekt portfolio rozwijany w kierunku C#/.NET, analityki biznesowej i AI-ready aplikacji dla środowisk finansowych.

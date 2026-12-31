# Employee Management System
## ASP.NET Core MVC (.NET 10) with EF Core Code First, Repository and Service Layers

**Hands-on training tutorial | Visual Studio 2026 | SQL Server 2019**

Build a simple employee management application from scratch. Create every employee-related model, context, interface, repository, service, controller and view manually. **Do not use MVC scaffolding.** EF Core migrations generate database schema instructions, not MVC controllers or views.

## 1. Learning objectives

- Understand MVC project structure and the responsibility of each layer.
- Use Entity Framework Core Code First with SQL Server.
- Implement repository and service patterns, interfaces and constructor dependency injection.
- Implement CRUD: list, create, edit and delete employees.
- Implement model binding, data annotations, client-side and server-side validation.
- Apply business validation to prevent duplicate email addresses.
- Use Razor Views, Tag Helpers and a reusable Partial View.
- Create and update the database with migrations.

| Technology / concept | Purpose |
|---|---|
| Visual Studio 2026 | Development environment |
| ASP.NET Core MVC, .NET 10 | Web application framework |
| EF Core 10 | Object-relational mapping (ORM) |
| SQL Server 2019 | Relational database |
| Code First | Generate database schema from C# entities |
| Repository | Encapsulate database operations |
| Service | Implement business rules |
| Dependency injection | Supply required dependencies |
| Razor | Generate HTML |
| Data annotations | Input validation and model metadata |

### Expected application

| ID | Employee | Department | Salary | Actions |
|---|---|---|---:|---|
| 1 | Arun Kumar | IT | 45,000 | Edit / Delete |
| 2 | Priya Sharma | HR | 38,000 | Edit / Delete |
| 3 | Karthik Raj | Finance | 52,000 | Edit / Delete |

An **Add Employee** button opens a registration form. These sample rows are illustrative; the database starts empty.

## 2. Application architecture

```mermaid
flowchart TD
    A["Browser / Razor View<br/>Display and collect information"] <--> B["EmployeeController<br/>HTTP requests and responses"]
    B <--> C["IEmployeeService / EmployeeService<br/>Business rules"]
    C <--> D["IEmployeeRepository / EmployeeRepository<br/>Data access"]
    D <--> E["AppDbContext / EF Core<br/>Object-relational mapping"]
    E <--> F[("SQL Server<br/>Employee records")]
```

| Layer | Responsibility | Example |
|---|---|---|
| Model | Represent application data | Name, Email, Salary |
| DbContext | Manage interaction with SQL Server through EF Core | DbSet<Employee> |
| Repository | Retrieve and persist data | Find, insert, update, delete |
| Service | Apply business rules | Reject duplicate email registration |
| Controller | Handle HTTP requests and select responses | Return a view or redirect |
| View | Display user interface | Employee registration form |

### Why not do everything in the controller?

A controller that validates input, queries the database, applies business rules, saves records and returns responses becomes difficult to test and maintain. Separating concerns lets business rules be reused and lets data access change independently of presentation.

| Repository | Service |
|---|---|
| How do I access the data? | What should the application do? |
| Uses AppDbContext | Uses repository interface |
| Finds a record by email | Decides whether registration is permitted |
| Saves employee details | Checks rules before saving |

EF Core's DbContext and DbSet already provide unit-of-work and repository-like functionality. A custom repository is not mandatory for every EF Core application; we implement one to learn abstraction, interfaces, separation of concerns and testability.

## 3. Create the MVC project manually

### Step 3.1 — Create project in Visual Studio

1. Open Visual Studio 2026.
2. Select **Create a new project**.
3. Choose **ASP.NET Core Web App (Model-View-Controller)** using C#.
4. Click **Next** and enter the following:

| Setting | Value |
|---|---|
| Project name | EmployeeManagement.Mvc |
| Solution name | EmployeeManagement |
| Framework | .NET 10.0 |
| Authentication | None |
| Configure for HTTPS | Yes |
| Container support | No |

5. Click **Create**.
6. Press **Ctrl + F5** to verify the default MVC application.

If the template or framework is unavailable, use Visual Studio Installer to install the ASP.NET and web development workload and .NET 10 SDK.

### Step 3.2 — Understand the default folders

- Controllers: receives requests.
- Models: application data classes.
- Views: Razor .cshtml files.
- wwwroot: CSS, JavaScript, images and other static assets.
- Properties/launchSettings.json: local development launch profiles.
- appsettings.json: configuration such as connection strings.
- Program.cs: application startup, DI, middleware and routes.
- .csproj: target framework and NuGet dependencies.

### Step 3.3 — Add folders

Right-click the project > Add > New Folder. Create **Data**, **Repositories**, and **Services**.

Final employee-specific structure (existing template files are omitted):

```text
EmployeeManagement.Mvc/
├── Models/
│   └── Employee.cs
├── Data/
│   └── AppDbContext.cs
├── Repositories/
│   ├── IEmployeeRepository.cs
│   └── EmployeeRepository.cs
├── Services/
│   ├── IEmployeeService.cs
│   └── EmployeeService.cs
├── Controllers/
│   └── EmployeeController.cs
├── Views/
│   ├── Employee/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── _EmployeeForm.cshtml
│   ├── Shared/
│   └── _ViewImports.cshtml
├── Migrations/ (generated by EF Core)
├── appsettings.json
└── Program.cs
```

## 4. Install EF Core NuGet packages

Right-click the project > **Manage NuGet Packages** > **Browse**. Install these packages using the same stable **10.0.x** version.

| Package | Purpose |
|---|---|
| Microsoft.EntityFrameworkCore.SqlServer | SQL Server provider |
| Microsoft.EntityFrameworkCore.Tools | Visual Studio Package Manager Console migration commands |
| Microsoft.EntityFrameworkCore.Design | EF Core design-time operations |

Verify them under Dependencies > Packages.

Without EF Core, you normally write SQL and map records yourself:

```sql
SELECT * FROM Employees;
```

With EF Core:

```csharp
_context.Employees.ToList();
```

EF Core translates the query into SQL, executes it and converts results into C# objects.

## 5. Create the Employee model

Right-click Models > Add > Class. Name it **Employee.cs**.

**File: Models/Employee.cs**

```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Mvc.Models;

[Index(nameof(Email), IsUnique = true)]
public class Employee
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Employee name is required.")]
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "Name must contain 3 to 100 characters.")]
    [Display(Name = "Employee Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Department is required.")]
    [StringLength(50)]
    public string Department { get; set; } = string.Empty;

    [Range(10000, 1000000,
        ErrorMessage = "Salary must be between 10,000 and 10,00,000.")]
    [Precision(12, 2)]
    public decimal Salary { get; set; }
}
```

### What is a model?

A C# class representing application data. An Employee object represents one employee record.

| C# property | SQL column |
|---|---|
| int Id | int, primary key (identity by convention) |
| string Name | nvarchar(100) |
| string Email | nvarchar(150), unique index |
| string Department | nvarchar(50) |
| decimal Salary | decimal(12,2) |

### Data annotations

| Attribute | Purpose | MVC validation | Database mapping or constraint |
|---|---|---|---|
| [Key] | Primary key | No | Primary key |
| [Required] | Prevent missing or empty input | Yes | NOT NULL for mapped properties |
| [StringLength] | Restrict string length | Yes | Maximum column length |
| [EmailAddress] | Validate email format | Yes | No email-format constraint |
| [Range] | Numeric range | Yes | No automatic CHECK constraint |
| [Display] | Friendly label | No | No |
| [Precision] | Decimal precision and scale | No | decimal(12,2) |
| [Index] | EF Core index configuration | No | Unique index here |

A non-nullable decimal value must be convertible from form input; a missing/invalid numeric input may produce a model-binding error. The range annotation ensures that a default zero is also invalid. The salary range is a sample application rule, not a universal HR policy.

## 6. Create the database context

Right-click Data > Add > Class. Name it AppDbContext.cs.

**File: Data/AppDbContext.cs**

```csharp
using EmployeeManagement.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Mvc.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
}
```

### What is DbContext?

The main EF Core class that manages database interactions, query execution, entity mapping, change tracking and persistence.

```mermaid
flowchart TD
    A["C# Employee objects"] <--> B["AppDbContext"]
    B --> C["Query execution"]
    B --> D["Change tracking"]
    B --> E["Object-relational mapping"]
    B --> F["SaveChanges"]
    B <--> G[("SQL Server")]
```

### What is DbSet?

DbSet<Employee> represents a collection of Employee entities that can be queried and modified.

| Operation | EF Core code |
|---|---|
| SELECT all | _context.Employees.ToList() |
| Find by primary key | _context.Employees.Find(id) |
| Prepare INSERT | _context.Employees.Add(employee) |
| Prepare DELETE | _context.Employees.Remove(employee) |
| Persist changes | _context.SaveChanges() |

Add() alone normally marks an entity for insertion. SaveChanges() performs the database operation.

DbContextOptions<AppDbContext> supplies the database provider, connection string and other EF Core configuration.

## 7. Configure the SQL Server connection

### Step 7.1 — Identify the SQL Server instance

Open SSMS and identify the server name used to connect.

| Installation | Common server name |
|---|---|
| Default local SQL Server | localhost |
| SQL Express | .\SQLEXPRESS |
| LocalDB | (localdb)\MSSQLLocalDB |

### Step 7.2 — Configure appsettings.json

**File: appsettings.json**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EmployeeManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

| Parameter | Explanation |
|---|---|
| Server=localhost | SQL Server instance |
| Database=EmployeeManagementDb | Database name |
| Trusted_Connection=True | Windows Authentication |
| TrustServerCertificate=True | Bypass normal server certificate validation for this local lab |

For SQL Express, replace the connection string with:

```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=EmployeeManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

Use your actual server name and ensure your Windows account can create the database. TrustServerCertificate=True is for local development convenience, not a recommended production setting.

## 8. Register DbContext in Program.cs

Open Program.cs. Add the namespaces at the top:

```csharp
using EmployeeManagement.Mvc.Data;
using Microsoft.EntityFrameworkCore;
```

Immediately after the existing AddControllersWithViews() statement, add:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));
```

The beginning of Program.cs now looks like:

```csharp
using EmployeeManagement.Mvc.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

var app = builder.Build();

// Keep the remaining existing template code.
```

UseSqlServer() selects SQL Server as the database provider. Registering DbContext allows ASP.NET Core's dependency injection container to supply it to the classes that require it.

Build using **Ctrl + Shift + B**.

## 9. Implement EF Core Code First migrations

Code First means writing C# entity classes first, then generating and applying database schema changes.

```mermaid
flowchart TD
    A["Employee.cs: properties and annotations"] --> B["AppDbContext: register entity"]
    B --> C["Add-Migration InitialCreate: generate schema instructions"]
    C --> D["Update-Database: apply migration"]
    D --> E[("EmployeeManagementDb / Employees")]
```

### Step 9.1 — Generate the initial migration

Visual Studio > Tools > NuGet Package Manager > Package Manager Console.

Ensure EmployeeManagement.Mvc is both the startup project and the PMC default project.

```powershell
Add-Migration InitialCreate
```

This generates instructions; it does not apply them to SQL Server.

```text
Migrations/
├── <timestamp>_InitialCreate.cs
├── <timestamp>_InitialCreate.Designer.cs
└── AppDbContextModelSnapshot.cs
```

| File | Purpose |
|---|---|
| InitialCreate.cs | Schema change instructions |
| InitialCreate.Designer.cs | Migration metadata |
| AppDbContextModelSnapshot.cs | Snapshot of the EF model |

Up() applies schema changes; Down() reverses them.

### Step 9.2 — Apply migration

```powershell
Update-Database
```

EF Core creates the database if required and applies the migration.

### Step 9.3 — Verify in SSMS

Refresh Databases and expand EmployeeManagementDb > Tables.

```text
EmployeeManagementDb
└── Tables
    ├── dbo.Employees
    └── dbo.__EFMigrationsHistory
```

```sql
USE EmployeeManagementDb;
SELECT * FROM Employees;
```

Expected: an empty Employees table. We did not manually create the table in SSMS.

## 10. Implement the Repository Pattern

A repository abstracts data access. The service requests data operations without needing to know how EF Core executes them.

```mermaid
flowchart TD
    A["EmployeeService: request all employees"] --> B["IEmployeeRepository.GetAll()"]
    B --> C["EmployeeRepository: EF Core query"]
    C --> D[("SQL Server")]
```

### Step 10.1 — Repository interface

Right-click Repositories > Add > New Item > Interface.

**File: Repositories/IEmployeeRepository.cs**

```csharp
using EmployeeManagement.Mvc.Models;

namespace EmployeeManagement.Mvc.Repositories;

public interface IEmployeeRepository
{
    List<Employee> GetAll();

    Employee? GetById(int id);

    bool EmailExists(string email, int excludeId = 0);

    void Add(Employee employee);

    void Save();

    void Delete(Employee employee);
}
```

The interface defines what operations are available, not how they work. A fake implementation can be substituted for testing.

### Step 10.2 — Repository implementation

Right-click Repositories > Add > Class.

**File: Repositories/EmployeeRepository.cs**

```csharp
using EmployeeManagement.Mvc.Data;
using EmployeeManagement.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Mvc.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Employee> GetAll()
    {
        return _context.Employees
            .AsNoTracking()
            .ToList();
    }

    public Employee? GetById(int id)
    {
        return _context.Employees.Find(id);
    }

    public bool EmailExists(string email, int excludeId = 0)
    {
        return _context.Employees.Any(e =>
            e.Email == email && e.Id != excludeId);
    }

    public void Add(Employee employee)
    {
        _context.Employees.Add(employee);
        _context.SaveChanges();
    }

    public void Save()
    {
        _context.SaveChanges();
    }

    public void Delete(Employee employee)
    {
        _context.Employees.Remove(employee);
        _context.SaveChanges();
    }
}
```

### Understand the implementation

| Construct | Explanation |
|---|---|
| readonly AppDbContext _context | Holds the injected database context |
| EmployeeRepository(AppDbContext context) | Constructor injection; receives an existing dependency |
| ToList() | Executes the query and materializes the results |
| AsNoTracking() | Efficient read-only listing; no entity tracking required |
| Find(id) | Finds an entity by primary key; result is tracked |
| Any(...) | Determines whether a matching record exists |
| excludeId | Excludes the current employee during edit duplicate checks |
| Add() and SaveChanges() | Prepare and persist a new record |
| Save() | Persist changes to tracked entities |
| Remove() and SaveChanges() | Prepare and persist deletion |

The repository returns data or performs data access operations. It does not display HTML, return views, handle HTTP requests or decide whether employee registration should be allowed.

## 11. Implement the Service Layer

Business rule: an employee cannot be registered using an email already assigned to another employee.

| Question | Layer |
|---|---|
| Does this email exist in SQL Server? | Repository |
| Should this registration be allowed? | Service |
| How do we display the error? | Controller and View |

```mermaid
flowchart TD
    A["Registration request"] --> B["Service asks repository whether email exists"]
    B --> C{"Email already exists?"}
    C -- Yes --> D["Reject: return false"]
    C -- No --> E["Save employee through repository"]
    E --> F["Return true"]
```

### Step 11.1 — Service interface

Right-click Services > Add > New Item > Interface.

**File: Services/IEmployeeService.cs**

```csharp
using EmployeeManagement.Mvc.Models;

namespace EmployeeManagement.Mvc.Services;

public interface IEmployeeService
{
    List<Employee> GetAll();

    Employee? GetById(int id);

    bool Create(Employee employee);

    bool Update(Employee existing, Employee input);

    bool Delete(int id);
}
```

### Step 11.2 — Service implementation

Right-click Services > Add > Class.

**File: Services/EmployeeService.cs**

```csharp
using EmployeeManagement.Mvc.Models;
using EmployeeManagement.Mvc.Repositories;

namespace EmployeeManagement.Mvc.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public List<Employee> GetAll()
    {
        return _repository.GetAll();
    }

    public Employee? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public bool Create(Employee employee)
    {
        if (_repository.EmailExists(employee.Email))
        {
            return false;
        }

        _repository.Add(employee);

        return true;
    }

    public bool Update(Employee existing, Employee input)
    {
        if (_repository.EmailExists(input.Email, existing.Id))
        {
            return false;
        }

        existing.Name = input.Name;
        existing.Email = input.Email;
        existing.Department = input.Department;
        existing.Salary = input.Salary;

        _repository.Save();

        return true;
    }

    public bool Delete(int id)
    {
        var employee = _repository.GetById(id);

        if (employee == null)
        {
            return false;
        }

        _repository.Delete(employee);

        return true;
    }
}
```

### Why inject the interface?

The service depends on IEmployeeRepository instead of directly depending on the EmployeeRepository class. The data access implementation can be substituted without changing the service's business logic. This demonstrates separation of concerns and dependency inversion.

The repository answers whether an email exists. The service makes a decision using that result. During update, we copy only allowed fields into the existing tracked employee. Save() persists the modifications.

The service does not need to call _context.Employees or know which SQL statements are executed.

## 12. Register repository and service using Dependency Injection

Open Program.cs and add:

```csharp
using EmployeeManagement.Mvc.Repositories;
using EmployeeManagement.Mvc.Services;
```

Before builder.Build(), add:

```csharp
builder.Services.AddScoped<
    IEmployeeRepository, EmployeeRepository>();

builder.Services.AddScoped<
    IEmployeeService, EmployeeService>();
```

| Lifetime | Behaviour |
|---|---|
| Singleton | One instance for application lifetime |
| Scoped | One instance per request scope |
| Transient | New instance whenever resolved |

AddDbContext registers DbContext with a scoped lifetime by default. Scoped repository and service registrations allow the appropriate DbContext to be shared within an HTTP request.

```mermaid
flowchart TD
    A["EmployeeController"] -->|"Requires IEmployeeService"| B["EmployeeService"]
    B -->|"Requires IEmployeeRepository"| C["EmployeeRepository"]
    C -->|"Requires DbContext"| D["AppDbContext"]
    D --> E["DbContextOptions / SQL Server"]
```

The DI container creates and supplies the objects automatically; no manual new EmployeeRepository(...) or new EmployeeService(...) is necessary.

## 13. Create EmployeeController manually

Right-click Controllers > Add > Class. Do not choose a scaffolded CRUD controller.

**File: Controllers/EmployeeController.cs**

```csharp
using EmployeeManagement.Mvc.Models;
using EmployeeManagement.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Mvc.Controllers;

public class EmployeeController : Controller
{
    private readonly IEmployeeService _service;

    public EmployeeController(IEmployeeService service)
    {
        _service = service;
    }

    // Display all employees
    [HttpGet]
    public IActionResult Index()
    {
        var employees = _service.GetAll();

        return View(employees);
    }

    // Display registration form
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // Receive registration form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind("Name,Email,Department,Salary")] Employee employee)
    {
        if (!ModelState.IsValid)
        {
            return View(employee);
        }

        if (!_service.Create(employee))
        {
            ModelState.AddModelError(
                nameof(Employee.Email),
                "This email address already exists.");

            return View(employee);
        }

        return RedirectToAction(nameof(Index));
    }

    // Display edit form
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var employee = _service.GetById(id);

        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }

    // Receive modified employee details
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        int id,
        [Bind("Name,Email,Department,Salary")] Employee input)
    {
        var existing = _service.GetById(id);

        if (existing == null)
        {
            return NotFound();
        }

        input.Id = id;

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        if (!_service.Update(existing, input))
        {
            ModelState.AddModelError(
                nameof(Employee.Email),
                "This email address already exists.");

            return View(input);
        }

        return RedirectToAction(nameof(Index));
    }

    // Delete an employee
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (!_service.Delete(id))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}
```

| HTTP method | Action | Purpose |
|---|---|---|
| GET | Index | Display employee list |
| GET | Create | Display empty registration form |
| POST | Create | Receive and save registration |
| GET | Edit | Display existing employee |
| POST | Edit | Save modified employee |
| POST | Delete | Delete employee |

### IActionResult

IActionResult represents the HTTP response returned by an MVC action.

- return View(): render a Razor View.
- return View(employee): render view with a model.
- return RedirectToAction(nameof(Index)): redirect browser to Index.
- return NotFound(): return HTTP 404.

### Model binding

MVC converts form values into C# action parameters and objects before calling the action. For example:

```text
Name = Arun Kumar
Email = arun@example.com
Department = IT
Salary = 45000
```

MVC populates the Employee parameter without manually reading each field.

[Bind("Name,Email,Department,Salary")] restricts properties bound from the incoming request. Id is assigned on the server in Edit, using the selected record. This is a simple overposting protection approach. Dedicated form input view models are preferable for larger applications.

## 14. Understand Model Validation

1. Model binding populates Employee.
2. MVC evaluates validation annotations.
3. Binding and validation errors are stored in ModelState.
4. Controller inspects ModelState.IsValid.
5. Invalid data returns to the view with errors.
6. Valid data is passed to the service for business validation.

```csharp
if (!ModelState.IsValid)
{
    return View(employee);
}
```

Standard MVC controllers must explicitly check ModelState.IsValid before saving.

| Validation level | Example |
|---|---|
| Client-side | Browser displays required field error |
| Server-side | ModelState.IsValid |
| Business validation | Service rejects existing email |
| Database constraint | Unique email index, NOT NULL, primary key |

Client-side validation can be bypassed. Server-side validation is essential. Duplicate email validation in the service is a business rule, not the same as [EmailAddress], which checks format.

### Practice validation test data

| Name | Email | Department | Salary | Expected |
|---|---|---|---:|---|
| Empty | Empty | Empty | 0 | Required/range errors |
| AB | wrong-email | IT | 5000 | Name, email and salary errors |
| Arun Kumar | arun@example.com | IT | 45000 | Valid input; service checks duplicate email |
| Karthik Raj | arun@example.com | Finance | 52000 | Duplicate email if first valid record was saved |

## 15. Create Razor Views manually

Right-click Views > Add > New Folder. Name it **Employee**.

MVC convention locates Views/Employee/Index.cshtml for EmployeeController.Index(), and similarly for Create and Edit.

For each file below, use Add > New Item > Razor View - Empty (or create a text file with .cshtml extension). Do **not** use MVC scaffolding.

### Step 15.1 — Employee list view

**File: Views/Employee/Index.cshtml**

```cshtml
@model IEnumerable<EmployeeManagement.Mvc.Models.Employee>

@{
    ViewData["Title"] = "Employees";
}

<h2>Employee Management</h2>

<a asp-action="Create"
   class="btn btn-primary mb-3">
    Add Employee
</a>

<table class="table table-bordered table-striped">
    <thead>
        <tr>
            <th>ID</th>
            <th>Employee Name</th>
            <th>Email</th>
            <th>Department</th>
            <th>Salary</th>
            <th>Actions</th>
        </tr>
    </thead>

    <tbody>
        @foreach (var employee in Model)
        {
            <tr>
                <td>@employee.Id</td>
                <td>@employee.Name</td>
                <td>@employee.Email</td>
                <td>@employee.Department</td>
                <td>@employee.Salary.ToString("N2")</td>

                <td>
                    <a asp-action="Edit"
                       asp-route-id="@employee.Id"
                       class="btn btn-warning btn-sm">
                        Edit
                    </a>

                    <form asp-action="Delete"
                          asp-route-id="@employee.Id"
                          method="post"
                          class="d-inline">

                        <button type="submit"
                                class="btn btn-danger btn-sm"
                                onclick="return confirm('Delete this employee?');">
                            Delete
                        </button>

                    </form>
                </td>
            </tr>
        }
    </tbody>
</table>
```

@model declares a strongly typed view. The controller supplies a collection using return View(employees). The view uses foreach to render one row per Employee.

### Step 15.2 — Reusable employee form Partial View

**File: Views/Employee/_EmployeeForm.cshtml**

```cshtml
@model EmployeeManagement.Mvc.Models.Employee

<div asp-validation-summary="ModelOnly"
     class="text-danger">
</div>

<div class="mb-3">

    <label asp-for="Name" class="form-label"></label>

    <input asp-for="Name" class="form-control" />

    <span asp-validation-for="Name"
          class="text-danger"></span>
</div>

<div class="mb-3">

    <label asp-for="Email" class="form-label"></label>

    <input asp-for="Email" class="form-control" />

    <span asp-validation-for="Email"
          class="text-danger"></span>
</div>

<div class="mb-3">

    <label asp-for="Department"
           class="form-label"></label>

    <input asp-for="Department"
           class="form-control" />

    <span asp-validation-for="Department"
          class="text-danger"></span>
</div>

<div class="mb-3">

    <label asp-for="Salary" class="form-label"></label>

    <input asp-for="Salary"
           type="number"
           step="0.01"
           class="form-control" />

    <span asp-validation-for="Salary"
          class="text-danger"></span>
</div>
```

### Why a Partial View?

Create and Edit both need the same inputs. A Partial View is reusable Razor markup that prevents duplicated HTML and follows DRY (Don't Repeat Yourself).

```mermaid
flowchart TD
    A["Create.cshtml: register employee"] --> C["_EmployeeForm.cshtml"]
    B["Edit.cshtml: modify employee"] --> C
    C --> D["Name / Email / Department / Salary"]
```

### Step 15.3 — Create View

**File: Views/Employee/Create.cshtml**

```cshtml
@model EmployeeManagement.Mvc.Models.Employee

@{
    ViewData["Title"] = "Add Employee";
}

<h2>Add Employee</h2>

<form asp-action="Create" method="post">

    <partial name="_EmployeeForm" />

    <button type="submit"
            class="btn btn-success">
        Save Employee
    </button>

    <a asp-action="Index"
       class="btn btn-secondary">
        Cancel
    </a>

</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

### Step 15.4 — Edit View

**File: Views/Employee/Edit.cshtml**

```cshtml
@model EmployeeManagement.Mvc.Models.Employee

@{
    ViewData["Title"] = "Edit Employee";
}

<h2>Edit Employee</h2>

<form asp-action="Edit"
      asp-route-id="@Model.Id"
      method="post">

    <partial name="_EmployeeForm" />

    <button type="submit"
            class="btn btn-success">
        Update Employee
    </button>

    <a asp-action="Index"
       class="btn btn-secondary">
        Cancel
    </a>

</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

A separate Delete view is unnecessary for this lab. Delete is a POST form in Index with a browser confirmation prompt.

## 16. Understand Razor Tag Helpers

| Tag Helper | Purpose |
|---|---|
| asp-for | Connect HTML input or label to model property |
| asp-action | Generate action URL |
| asp-route-id | Pass route parameter |
| asp-validation-for | Display property validation errors |
| asp-validation-summary | Display a validation summary |
| partial | Render a reusable Partial View |

For example:

```cshtml
<input asp-for="Name" />
```

May generate HTML resembling:

```html
<input type="text" id="Name" name="Name"
       data-val="true"
       data-val-required="Employee name is required." />
```

Data annotations provide the validation metadata.

Verify **Views/_ViewImports.cshtml** contains:

```cshtml
@using EmployeeManagement.Mvc
@using EmployeeManagement.Mvc.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

The template includes Views/Shared/_ValidationScriptsPartial.cshtml, which loads jQuery validation libraries. The Scripts section in Create and Edit renders that partial and activates client-side validation (assuming the default layout and scripts are retained).

### Antiforgery token

[ValidateAntiForgeryToken] protects POST actions against CSRF. The Form Tag Helper generates a token in the POST form, which MVC validates on the server. Do not use GET for deletion.

## 17. Configure the default route — Complete Program.cs

**File: Program.cs**

```csharp
using EmployeeManagement.Mvc.Data;
using EmployeeManagement.Mvc.Repositories;
using EmployeeManagement.Mvc.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register MVC
builder.Services.AddControllersWithViews();

// Register Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// Register repository
builder.Services.AddScoped<
    IEmployeeRepository, EmployeeRepository>();

// Register service
builder.Services.AddScoped<
    IEmployeeService, EmployeeService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employee}/{action=Index}/{id?}");

app.Run();
```

| URL | Controller | Action | Parameter |
|---|---|---|---|
| / | Employee | Index | None |
| /Employee | Employee | Index | None |
| /Employee/Create | Employee | Create | None |
| /Employee/Edit/1 | Employee | Edit | 1 |
| /Employee/Delete/1 | Employee | Delete | 1 (POST only) |

## 18. Execute and test

Build (Ctrl + Shift + B), then run (Ctrl + F5).

### Test 1 — Create

Click **Add Employee**.

| Field | Sample |
|---|---|
| Employee Name | Arun Kumar |
| Email | arun@example.com |
| Department | IT |
| Salary | 45000 |

Save. Expect successful validation, duplicate-email check, insertion, redirect to listing.

### Test 2 — Required fields and range

Submit empty inputs, then try invalid email, short name and salary 5000. Verify errors are displayed and no record is inserted.

### Test 3 — Duplicate email

Create a second employee with arun@example.com. Expected: "This email address already exists." No duplicate record.

### Test 4 — Edit

Click Edit beside Arun Kumar, change salary from 45000 to 50000 and save. Verify the updated listing. Keep the same email to verify the excludeId check.

### Test 5 — Delete

Click Delete and confirm. Verify the employee disappears. Try a nonexistent Edit ID, such as /Employee/Edit/99999. Expect HTTP 404.

### Test 6 — Verify in SSMS

```sql
USE EmployeeManagementDb;
SELECT Id, Name, Email, Department, Salary
FROM Employees;
```

## 19. Complete execution flow when saving employee

```mermaid
flowchart TD
    A["Browser: POST /Employee/Create"] --> B["Model binding: Employee object"]
    B --> C["Data annotation validation"]
    C --> D{"ModelState.IsValid?"}
    D -- No --> E["Return Create view with errors"]
    D -- Yes --> F["EmployeeService.Create"]
    F --> G["Repository checks email"]
    G --> H{"Duplicate email?"}
    H -- Yes --> I["Return false; controller adds error"]
    I --> E
    H -- No --> J["Repository Add + SaveChanges"]
    J --> K["EF Core sends parameterized INSERT"]
    K --> L[("SQL Server")]
    L --> M["RedirectToAction Index"]
    M --> N["Browser GET: updated listing"]
```

Post/Redirect/Get helps prevent a browser refresh from resubmitting the original POST.

## 20. Extend the model with another migration

Suppose HR requests a Designation field. Open Employee.cs and add:

```csharp
[StringLength(80)]
public string? Designation { get; set; }
```

Run in Package Manager Console:

```powershell
Add-Migration AddEmployeeDesignation
Update-Database
```

| Before | After |
|---|---|
| Id, Name, Email, Department, Salary | Id, Name, Email, Department, Salary, Designation |

The new nullable column is added without manually recreating the table.

To include the new field in the application, update the controller Bind lists, the form partial, service Update method and Index view if required.

## 21. Training checklist

- [ ] Create MVC project.
- [ ] Install EF Core NuGet packages.
- [ ] Create Data, Repositories and Services folders.
- [ ] Create Employee model and data annotations.
- [ ] Create AppDbContext.
- [ ] Configure SQL Server connection.
- [ ] Register DbContext.
- [ ] Execute Add-Migration and Update-Database.
- [ ] Verify database in SSMS.
- [ ] Create repository interface and implementation.
- [ ] Create service interface and implementation.
- [ ] Register repository and service in Program.cs.
- [ ] Create EmployeeController manually.
- [ ] Create Index view.
- [ ] Create reusable form Partial View.
- [ ] Create Create and Edit views.
- [ ] Configure default route.
- [ ] Test CRUD operations.
- [ ] Test model and business validation.
- [ ] Modify model and execute second migration.

## 22. Troubleshooting

| Error | Possible cause | Solution |
|---|---|---|
| Add-Migration not recognized | EF Core tools missing | Install Microsoft.EntityFrameworkCore.Tools |
| No DbContext was found | Incorrect startup/default project or context configuration | Select correct project and build |
| Network-related or instance-specific error | Wrong SQL Server name | Verify instance in SSMS |
| Login failed | Incorrect authentication or database permissions | Verify Windows login and SQL Server permissions |
| Unable to resolve service for type IEmployeeService | Missing DI registration | Add the corresponding AddScoped registration |
| Invalid object name Employees | Migration not applied | Run Update-Database against correct connection |
| The view Index was not found | Incorrect view location | Check Views/Employee/Index.cshtml |
| Validation errors not appearing | Missing Tag Helpers or validation scripts | Verify _ViewImports.cshtml and _ValidationScriptsPartial.cshtml |
| HTTP 404 | Wrong action, route or nonexistent employee | Verify routing and record ID |
| Database update exception for duplicate email | Concurrent requests or another writer | Unique database index protects data; handle the conflict in a production application |

## 23. Final responsibility summary

| Component | Question answered |
|---|---|
| Model | What data does the application manage? |
| Data annotations | What validation and mapping rules apply? |
| DbContext | How does EF Core interact with the database? |
| Migration | How is the database schema created or changed? |
| Repository | How are records retrieved and persisted? |
| Service | What business decisions should be made? |
| Controller | How should the HTTP request be handled? |
| View | How should data be presented? |
| Dependency injection | How are required objects supplied? |

### Next training session

Extend this same use case with a separate Department table, navigation properties, a foreign key and one-to-many EF Core relationships.

### Scope and limitations

This example deliberately uses synchronous EF Core operations, one entity model and a single MVC project for teaching. The unique index prevents concurrent duplicate email records, but the sample does not catch a concurrent unique-constraint conflict gracefully. Production applications should consider async operations, dedicated input view models, authorization, exception handling, database-level business constraints where needed and concurrency handling. The code has not been compiled or executed against your local SQL Server instance.

### Microsoft Learn reference material

- [EF Core installation](https://learn.microsoft.com/ef/core/get-started/overview/install)
- [SQL Server provider](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/)
- [EF Core Package Manager Console tools](https://learn.microsoft.com/en-us/ef/core/cli/powershell)
- [ASP.NET Core MVC validation](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-10.0)

**Markdown rendering note:** Architecture diagrams are supplied in Mermaid format. A Mermaid-compatible Markdown preview will render them as diagrams; otherwise their source remains readable. The previous chat's interactive validation demo is represented here by test data and expected results, and the progress tracker is a Markdown checklist.

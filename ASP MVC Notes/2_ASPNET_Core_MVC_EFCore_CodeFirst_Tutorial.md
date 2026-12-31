# Employee Management — Index, Create and Email Validation

## Continuation of the ASP.NET Core MVC (.NET 10) and EF Core Code First practical

Continue the existing `EmployeeManagement.Mvc` project. The Employee entity, AppDbContext, SQL Server connection and initial migration should already be completed.

In this iteration, we will display existing employee records, register new employees and validate the email address before saving.

```text
Browser / Razor View
         |
         v
EmployeeController
         |
         v
IEmployeeService / EmployeeService
         |
         v
IEmployeeRepository / EmployeeRepository
         |
         v
AppDbContext / EF Core
         |
         v
SQL Server
```

Before proceeding, confirm that the Employee model contains Id, Name, Email, Department and Salary, and that the Employees table has been created using the initial migration.

---

# 10. Implement the Repository Pattern

## 10.1 What is a repository?

A repository provides an abstraction over data access. The service does not need to know how EF Core retrieves or saves employee records.

| Method | Purpose |
|---|---|
| GetAll() | Retrieve all employee records |
| EmailExists() | Check for an existing email address |
| Add() | Add and persist a new employee |

## 10.2 Create the repository interface

If the Repositories folder does not exist, right-click the project → Add → New Folder → Repositories.

Right-click Repositories → Add → New Item → Interface (or create a class file and replace its contents).

**File: Repositories/IEmployeeRepository.cs**

```csharp
using EmployeeManagement.Mvc.Models;

namespace EmployeeManagement.Mvc.Repositories;

public interface IEmployeeRepository
{
    List<Employee> GetAll();

    bool EmailExists(string email);

    void Add(Employee employee);
}
```

### Why create an interface?

An interface defines what a class can do without specifying how it does it. The service can depend on this contract rather than on a specific EF Core implementation. This also allows a different repository implementation to be used during testing.

## 10.3 Create the repository implementation

Right-click Repositories → Add → Class → EmployeeRepository.cs.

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

    public bool EmailExists(string email)
    {
        return _context.Employees.Any(e => e.Email == email);
    }

    public void Add(Employee employee)
    {
        _context.Employees.Add(employee);
        _context.SaveChanges();
    }
}
```

## 10.4 Understand the repository implementation

### Constructor injection

```csharp
public EmployeeRepository(AppDbContext context)
{
    _context = context;
}
```

AppDbContext is supplied through dependency injection. We do not need to instantiate the context inside the repository.

### GetAll() — retrieving data

```csharp
return _context.Employees.AsNoTracking().ToList();
```

- AsNoTracking() avoids change tracking for the read-only listing.
- ToList() executes the query and materializes the returned records as Employee objects.

### EmailExists() — checking for duplicate email

```csharp
return _context.Employees.Any(e => e.Email == email);
```

Any() returns true when at least one record matches the given email address; otherwise it returns false. EF Core translates the query into SQL. Email equality follows the configured database collation.

### Add() — inserting data

```csharp
_context.Employees.Add(employee);
_context.SaveChanges();
```

Add() tracks the new employee as an added entity. SaveChanges() persists the pending operation to SQL Server.

The repository's responsibility is database access, not form handling, HTML rendering or deciding business rules.

---

# 11. Implement the Service Layer

## 11.1 Why do we need a service layer?

Business rule: an employee cannot be registered if another employee already uses the same email address.

| Responsibility | Layer |
|---|---|
| Check whether an email exists in the database | Repository |
| Decide whether registration is allowed | Service |
| Display the validation error | Controller and View |

```text
Employee registration
        |
        v
Check email through repository
        |
        v
Does email exist?
   |           |
  Yes          No
   |           |
Return false   Add employee and save
               |
               v
            Return true
```

## 11.2 Create the service interface

If necessary, create a Services folder under the project.

Right-click Services → Add → New Item → Interface.

**File: Services/IEmployeeService.cs**

```csharp
using EmployeeManagement.Mvc.Models;

namespace EmployeeManagement.Mvc.Services;

public interface IEmployeeService
{
    List<Employee> GetAll();

    bool Create(Employee employee);
}
```

## 11.3 Create the service implementation

Right-click Services → Add → Class → EmployeeService.cs.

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

    public bool Create(Employee employee)
    {
        if (_repository.EmailExists(employee.Email))
        {
            return false;
        }

        _repository.Add(employee);

        return true;
    }
}
```

## 11.4 Understand the service code

The service depends on IEmployeeRepository, not directly on EmployeeRepository or AppDbContext.

- GetAll() delegates the retrieval operation to the repository.
- Create() first applies the duplicate-email business rule.
- If the email exists, it returns false without saving the employee.
- Otherwise, it calls the repository's Add() method and returns true when persistence completes.

### Repository vs Service

| Repository | Service |
|---|---|
| How to access data? | What business operation should be performed? |
| Executes EF Core queries | Coordinates operations and business rules |
| Knows whether an email exists | Rejects registration if that email exists |
| Persists employee data | Requests persistence through the repository |

---

# 12. Register repository and service using Dependency Injection

Open the existing Program.cs.

Add these namespaces at the top if not already present:

```csharp
using EmployeeManagement.Mvc.Repositories;
using EmployeeManagement.Mvc.Services;
```

Before builder.Build(), register the interfaces and their implementations:

```csharp
builder.Services.AddScoped<
    IEmployeeRepository, EmployeeRepository>();

builder.Services.AddScoped<
    IEmployeeService, EmployeeService>();
```

## What does AddScoped mean?

AddScoped registers a service whose instance is reused within the same HTTP request scope. EF Core's AddDbContext registration is also scoped by default.

```text
EmployeeController
    requires IEmployeeService
           |
           v
EmployeeService
    requires IEmployeeRepository
           |
           v
EmployeeRepository
    requires AppDbContext
           |
           v
AppDbContext
    configured with SQL Server provider
```

ASP.NET Core resolves the dependency chain automatically.

---

# 13. Create EmployeeController

Right-click Controllers → Add → Class → EmployeeController.cs.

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
}
```

## 13.1 Understand the three action methods

| HTTP method | Action | Purpose |
|---|---|---|
| GET | Index() | Display all employees |
| GET | Create() | Display the empty registration form |
| POST | Create(Employee employee) | Validate and save submitted employee details |

### Index() — HTTP GET

The controller requests employee records from the service and passes the resulting list to the Index view.

### Create() — HTTP GET

When the user clicks Add Employee, the browser requests /Employee/Create. This method returns the registration form.

### Create(Employee employee) — HTTP POST

When the user submits the form, ASP.NET Core populates the Employee object with submitted values.

1. ModelState.IsValid checks the model validation results.
2. If validation fails, the same form is returned with errors.
3. If the model is valid, _service.Create() checks for an existing email and saves the record when allowed.
4. If the email exists, ModelState.AddModelError associates an error with the Email property.
5. If registration succeeds, RedirectToAction sends the browser back to Index.

## 13.2 What is IActionResult?

| Statement | Purpose |
|---|---|
| return View() | Display a Razor View |
| return View(employees) | Display a view with the employee collection |
| return View(employee) | Redisplay the form with submitted values and validation errors |
| return RedirectToAction(nameof(Index)) | Redirect to the employee list |

## 13.3 What is model binding?

When the registration form submits:

```text
Name = Arun Kumar
Email = arun@example.com
Department = IT
Salary = 45000
```

ASP.NET Core populates the Employee model before the POST action executes.

```csharp
[Bind("Name,Email,Department,Salary")]
```

The Bind attribute limits binding to the permitted properties for this action, excluding the database-generated Id.

---

# 14. Model validation and email validation

## 14.1 Verify the existing Employee model

The following model is used in the preceding Code First practical. Check that your existing model has the corresponding annotations.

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

If the unique Email index was not included in your existing database migration, review the current model and existing data, then create and apply a migration for the index. Resolve any existing duplicate emails before applying it.

## 14.2 Email validation rules

| Rule | Implementation | Example |
|---|---|---|
| Email is mandatory | [Required] | Empty email is rejected |
| Email format | [EmailAddress] | arunexample.com is rejected |
| Business validation | EmailExists() in repository, checked by service | An already registered address is rejected |
| Database uniqueness | Unique Email index | SQL Server rejects duplicate indexed values |

The EmailAddress annotation validates format; it does not verify that the mailbox exists.

## 14.3 ModelState

```csharp
if (!ModelState.IsValid)
{
    return View(employee);
}
```

ASP.NET Core binds submitted values, evaluates validation attributes and stores errors in ModelState. The controller must check ModelState before performing persistence.

For a duplicate address:

```csharp
ModelState.AddModelError(
    nameof(Employee.Email),
    "This email address already exists.");
```

The error is associated with the Email field so the view can display it beside the input.

The service's duplicate check handles normal sequential submissions. The unique database index enforces uniqueness even for concurrent submissions. Production code should also handle database update exceptions arising from concurrent duplicate requests; this simplified implementation retains the original teaching flow.

---

# 15. Create Razor Views

Right-click Views → Add → New Folder → Employee.

Create the following files using Add → New Item → Razor View (empty), or a blank .cshtml file.

```text
Views/
└── Employee/
    ├── Index.cshtml
    ├── Create.cshtml
    └── _EmployeeForm.cshtml
```

## 15.1 Create Index.cshtml

**File: Views/Employee/Index.cshtml**

```cshtml
@model IEnumerable<EmployeeManagement.Mvc.Models.Employee>

@{
    ViewData["Title"] = "Employees";
}

<h2>Employee Management</h2>

<a asp-action="Create" class="btn btn-primary mb-3">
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
            </tr>
        }
    </tbody>
</table>
```

### What is a strongly typed view?

```cshtml
@model IEnumerable<EmployeeManagement.Mvc.Models.Employee>
```

This declares that the view receives a collection of Employee objects. The controller passes this collection using return View(employees). The foreach loop generates a table row for each employee. The Add Employee link invokes the GET Create action.

## 15.2 Create the employee form partial view

**File: Views/Employee/_EmployeeForm.cshtml**

```cshtml
@model EmployeeManagement.Mvc.Models.Employee

<div asp-validation-summary="ModelOnly"
     class="text-danger"></div>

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
    <label asp-for="Department" class="form-label"></label>
    <input asp-for="Department" class="form-control" />
    <span asp-validation-for="Department"
          class="text-danger"></span>
</div>

<div class="mb-3">
    <label asp-for="Salary" class="form-label"></label>
    <input asp-for="Salary" type="number"
           step="0.01" class="form-control" />
    <span asp-validation-for="Salary"
          class="text-danger"></span>
</div>
```

A partial view is a separate Razor file that contains part of a page. This file contains the input controls and the field-level validation messages. Keeping the form fields separate preserves the existing project structure.

## 15.3 Create Create.cshtml

**File: Views/Employee/Create.cshtml**

```cshtml
@model EmployeeManagement.Mvc.Models.Employee

@{
    ViewData["Title"] = "Add Employee";
}

<h2>Add Employee</h2>

<form asp-action="Create" method="post">
    <partial name="_EmployeeForm" />

    <button type="submit" class="btn btn-success">
        Save Employee
    </button>

    <a asp-action="Index" class="btn btn-secondary">
        Cancel
    </a>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

The form submits the values to the POST Create action. The Cancel link returns to the employee listing.

---

# 16. Understand the Razor Tag Helpers

| Tag Helper | Purpose |
|---|---|
| asp-for | Connects an input or label to a model property |
| asp-action | Generates a URL for a controller action |
| asp-validation-for | Displays a validation error for the specified field |
| asp-validation-summary | Displays a summary of validation errors |
| partial | Renders a Razor partial view |

For the Email field:

```cshtml
<input asp-for="Email" class="form-control" />

<span asp-validation-for="Email" class="text-danger"></span>
```

The input is associated with Employee.Email, and the validation span displays any format, required-field or duplicate-email error associated with that property.

## 16.1 Verify Tag Helper configuration

**File: Views/_ViewImports.cshtml**

```cshtml
@using EmployeeManagement.Mvc
@using EmployeeManagement.Mvc.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

## 16.2 Enable client-side validation

The standard project includes Views/Shared/_ValidationScriptsPartial.cshtml. The Scripts section in Create.cshtml loads the validation scripts.

Client-side validation improves feedback, but server-side validation is always necessary because browser checks can be bypassed.

## 16.3 Antiforgery protection

```csharp
[ValidateAntiForgeryToken]
```

The Form Tag Helper supplies an antiforgery token in the POST form, and the attribute validates it before the action runs. This helps protect the registration request against cross-site request forgery (CSRF).

---

# 17. Configure the default route

Open Program.cs. Preserve the existing template and database configuration. The following complete example matches the supplied practical and opens the employee listing when the application starts.

**File: Program.cs**

```csharp
using EmployeeManagement.Mvc.Data;
using EmployeeManagement.Mvc.Repositories;
using EmployeeManagement.Mvc.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

builder.Services.AddScoped<
    IEmployeeRepository, EmployeeRepository>();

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

If your existing .NET 10 project uses MapStaticAssets() and WithStaticAssets(), retain those existing static-asset statements and change only the required service registrations and default route.

| URL | HTTP method | Action |
|---|---|---|
| / | GET | Index |
| /Employee | GET | Index |
| /Employee/Index | GET | Index |
| /Employee/Create | GET | Create form |
| /Employee/Create | POST | Process submitted form |

---

# 18. Execute and test the application

Save all files. Press Ctrl + Shift + B to build the project. Press Ctrl + F5 to run.

## Test 1 — Display employee listing

Open /Employee/Index. The Employee Management heading, Add Employee link and employee table should appear. If the database is empty, the table shows no data rows.

## Test 2 — Register an employee

Click Add Employee and enter:

| Field | Sample data |
|---|---|
| Employee Name | Arun Kumar |
| Email | arun@example.com |
| Department | IT |
| Salary | 45000 |

Click Save Employee.

Expected: the record is saved in SQL Server and the browser redirects to Index.

| ID | Employee Name | Email | Department | Salary |
|---|---|---|---|---:|
| 1 (example) | Arun Kumar | arun@example.com | IT | 45,000.00 |

## Test 3 — Required field validation

Leave the mandatory fields empty and submit.

Expected: required-field messages appear and no record is saved.

## Test 4 — Invalid email format

Enter valid values for the other fields and use arunexample.com for Email.

Expected: the message "Enter a valid email address." appears (browser or server validation feedback), and no record is saved.

## Test 5 — Duplicate email validation

Register another employee with valid values but the same email address: arun@example.com.

Expected: the message "This email address already exists." appears next to the Email field. The new record is not saved.

This error comes from the service's business rule, not from the EmailAddress annotation.

## Test 6 — Verify records in SQL Server

Open SQL Server Management Studio and connect to the same database instance. Execute:

```sql
USE EmployeeManagementDb;

SELECT Id, Name, Email, Department, Salary
FROM dbo.Employees;
```

Confirm that the successfully registered employee exists and the invalid or duplicate submissions did not create extra records.

---

# 19. Complete execution flow when saving an employee

```text
User submits registration form
         |
         v
POST /Employee/Create
         |
         v
Model binding + data annotation validation
         |
         v
EmployeeController.Create(employee)
         |
         v
ModelState.IsValid?
    |             |
   No            Yes
    |             |
Return form       v
with errors    EmployeeService.Create(employee)
                   |
                   v
              EmployeeRepository.EmailExists()
                   |
                   v
              Is email already registered?
                 |       |
                Yes      No
                 |       |
            Return false  v
                 |     EmployeeRepository.Add()
                 |        |
AddModelError    |        v
Return form <----+     SaveChanges()
                          |
                          v
                       SQL Server INSERT
                          |
                          v
                       RedirectToAction(Index)
                          |
                          v
                       GET /Employee/Index
```

The redirect after successful registration follows the Post-Redirect-Get (PRG) pattern, which helps avoid repeating the original form submission when refreshing the employee listing.

## Final project structure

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
│   │   └── _EmployeeForm.cshtml
│   ├── Shared/
│   │   └── _ValidationScriptsPartial.cshtml
│   └── _ViewImports.cshtml
├── Migrations/
├── appsettings.json
└── Program.cs
```

The notes build on the initial Code First setup and retain the original project namespace, repository/service layering and validation approach. The examples have not been executed against a live SQL Server instance for this export.

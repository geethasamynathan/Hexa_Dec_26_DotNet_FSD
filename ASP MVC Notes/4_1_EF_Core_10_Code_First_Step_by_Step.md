# Entity Framework Core — Code First and Database First

## 1. What is Entity Framework Core?

**Entity Framework Core (EF Core)** is an open-source, cross-platform object-relational mapper (ORM) for .NET. It allows a C# application to work with a relational database using classes, objects and LINQ queries.

With EF Core, developers can define their data model, query records, track changes and persist data using C# code. A database provider, such as the SQL Server provider, translates supported queries and operations into database-specific commands.

### What is Object-Relational Mapping (ORM)?

ORM connects the object-oriented structures in an application with the relational structures in a database.

| C# application | SQL Server |
|---|---|
| Class | Mapped table |
| Property | Mapped column |
| Object instance | Record (row) |
| Collection of entities | Queryable set of records |
| Entity identifier | Primary key |

For example:

```text
C# Employee object                       SQL Server Employees table
+---------------------------+            +----------------------------+
| Id = 1                    |            | Id | Name | Salary         |
| Name = "Arun Kumar"       |   EF Core  | 1  | Arun Kumar | 45000    |
| Salary = 45000            | <--------> |                            |
+---------------------------+            +----------------------------+
```

### Why use EF Core?

Without EF Core, developers commonly use ADO.NET to manage connections, execute SQL commands and transform returned rows into C# objects.

For example, to retrieve all employee records:

```sql
SELECT * FROM dbo.Employees;
```

Using EF Core:

```csharp
var employees = context.Employees.ToList();
```

EF Core translates the supported query into SQL, executes it through the configured provider and materializes the result as Employee objects.

To prepare a new employee for insertion:

```csharp
context.Employees.Add(employee);
context.SaveChanges();
```

The Add method tracks the new entity. SaveChanges persists the pending changes to the database.

### How does EF Core work?

```text
C# application
      |
      v
Entity classes + DbContext
      |
      v
EF Core (mapping, query translation, change tracking)
      |
      v
SQL Server provider
      |
      v
SQL Server database
```

EF Core reduces repetitive data-access code, but developers still need to understand SQL, constraints, relationships, indexes and database performance.

---

## 2. Different approaches in EF Core

EF Core provides two primary approaches to maintaining a relationship between the C# model and database schema.

1. **Code First**
2. **Database First (DB First)**

The main difference is which representation is the source of truth.

### 2.1 Code First approach

In Code First, we define the C# entity classes and their mapping configuration first. EF Core migrations are then used to create or progressively change the database schema.

```text
Create C# entity classes
          |
          v
Configure DbContext and database provider
          |
          v
Generate migration
          |
          v
Review migration
          |
          v
Apply migration
          |
          v
SQL Server database and tables
```

Example: An organization is developing a new Employee Management application. The developer defines the Employee class with properties Id, Name, Email, Department and Salary. EF Core uses this model to generate a migration containing the table definition. Applying the migration creates the database and Employees table if they do not already exist.

When the requirements change, the developer updates the C# model, creates another migration and applies it to the database.

**When to use Code First**

- Starting a new application with a new database.
- Application developers manage the database schema.
- Database changes need to be tracked in source control.
- The team needs a controlled, repeatable process for schema evolution.

**Advantages:** Database definitions evolve alongside application code; migration files document changes; development databases can be created consistently.

**Considerations:** Migrations must be reviewed before application, particularly when removing columns or modifying existing data. Production changes need appropriate database backups, deployment reviews and permissions.

### 2.2 Database First approach

In Database First, the database schema is created or maintained first. EF Core uses reverse engineering to generate entity classes and a DbContext based on the existing database schema.

```text
Existing SQL Server database
          |
          v
Existing tables, columns, keys and relationships
          |
          v
Reverse engineering
          |
          v
C# entities + DbContext
          |
          v
Application queries and updates data
```

Example: An organization already has an HR database containing employee, department and attendance tables. A new C# application needs to work with those tables. Rather than designing another schema, the developer generates or maps entities to the existing database structure.

When the database schema changes, the C# mappings need to be updated or regenerated. Existing custom code should be preserved and mapping changes reviewed.

**When to use Database First**

- An existing database contains production data.
- Database administrators control schema modifications.
- Multiple applications share a database.
- The database design must follow existing organizational standards.

**Advantages:** Existing schema, relationships and data can be reused; the database remains the source of truth.

**Considerations:** Model changes must be coordinated with database changes. Not every database feature or business validation rule becomes an equivalent C# annotation.

### 2.3 Code First vs Database First

| Parameter | Code First | Database First |
|---|---|---|
| Starting point | C# entity classes | Existing database schema |
| Source of truth | EF Core model | Database schema |
| Model creation | Written by the developer | Generated or mapped from the database |
| Database schema | Created and evolved using migrations | Created and maintained independently |
| Schema change workflow | Change model → migration → database | Change database → update model |
| Best suited for | New application/database | Existing or DBA-managed databases |
| Example | New employee management system | Integrating with an existing HR database |

A team may also adopt a hybrid mapping workflow, managing the database and C# model separately. The two approaches above are the primary workflows taught in this guide.

---

# Practical: EF Core Code First — Employee Management

**Business scenario:** Create a database to store employee details, including employee name, email address, department and salary.

The practical starts with a single entity and ends with a verified SQL Server table. Participants will create the C# files manually and use EF Core migrations to manage the schema.

## Step 1 — Create the project in Visual Studio 2026

Ensure Visual Studio has .NET 10 installed, SQL Server 2019 or another supported SQL Server instance is running locally, and SQL Server Management Studio (SSMS) can connect to it.

1. Open Visual Studio 2026.
2. Select **Create a new project**.
3. Search for **Console App**.
4. Select the C# Console App template.
5. Click Next.
6. Enter these values:

| Property | Value |
|---|---|
| Project name | EmployeeManagement |
| Solution name | EmployeeManagement |
| Framework | .NET 10.0 |

7. Click Create.
8. Press Ctrl + F5. Verify that the default application runs.

### Create folders manually

In Solution Explorer, right-click the EmployeeManagement project → Add → New Folder.

Create:
- Models
- Data

The initial structure is:

```text
EmployeeManagement/
├── Models/
├── Data/
├── Program.cs
└── EmployeeManagement.csproj
```

## Step 2 — Install EF Core NuGet packages

1. Right-click the EmployeeManagement project.
2. Select **Manage NuGet Packages**.
3. Select the **Browse** tab.
4. Search for and install these packages individually:

| NuGet package | Why it is required |
|---|---|
| Microsoft.EntityFrameworkCore.SqlServer | SQL Server provider for EF Core |
| Microsoft.EntityFrameworkCore.Tools | Enables migration commands in Visual Studio Package Manager Console |
| Microsoft.EntityFrameworkCore.Design | Supports EF Core design-time operations |
| Microsoft.Extensions.Configuration.Json | Reads the connection string from appsettings.json |

Choose stable, matching 10.0.x versions for the three EF Core packages and a stable 10.0.x version for the configuration package.

Expand Dependencies → Packages to verify that the packages are installed.

## Step 3 — Create the Employee entity

Right-click Models → Add → Class.

Name: `Employee.cs`

File: **Models/Employee.cs**

```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Models;

[Index(nameof(Email), IsUnique = true)]
public class Employee
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Employee name is required.")]
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "Name must contain 3 to 100 characters.")]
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

### What is an entity?

An entity is a C# class representing data with an identity. In this example, each Employee object represents one employee record. Its Id identifies the record.

### Expected SQL Server mapping

| C# property | C# type | SQL Server type | Expected constraint |
|---|---|---|---|
| Id | int | int | Primary key, identity by convention |
| Name | string | nvarchar(100) | NOT NULL |
| Email | string | nvarchar(150) | NOT NULL, unique index |
| Department | string | nvarchar(50) | NOT NULL |
| Salary | decimal | decimal(12,2) | NOT NULL |

### Understand data annotations

Data annotations are attributes attached to classes and properties to specify rules and mapping information.

| Annotation | Purpose |
|---|---|
| [Key] | Identifies the primary key. |
| [Required] | Marks a property as required. Also configures a non-nullable mapped column for these strings. |
| [StringLength(100)] | Specifies the maximum mapped string length and supports application validation. |
| [StringLength(100, MinimumLength = 3)] | Specifies an application-level minimum length and a maximum mapped length. |
| [EmailAddress] | Validates email format when application validation is invoked. |
| [Range] | Validates numeric limits when application validation is invoked. |
| [Precision(12, 2)] | Configures 12 total decimal digits, of which 2 are after the decimal point. |
| [Index(nameof(Email), IsUnique = true)] | Creates a unique index for Email. |

### Application validation vs database constraints

Not every annotation becomes a database constraint.

| Annotation | Application validation | SQL Server mapping/constraint |
|---|---|---|
| Required | Rejects missing/empty strings when validated | NOT NULL; does not prevent empty strings by itself |
| StringLength | Validates specified lengths | Maximum column length; no automatic minimum-length constraint |
| EmailAddress | Checks email format | No automatic email-format constraint |
| Range | Checks salary range | No automatic CHECK constraint |
| Key | Not a validation rule | Primary key |
| Index (unique) | Not a validation rule | Unique index |
| Precision | Not a validation rule | Decimal precision and scale |

**Important:** EF Core does not automatically execute all DataAnnotations validation rules when SaveChanges is called. A standalone C# application can explicitly validate an employee using the DataAnnotations Validator, as shown later.

## Step 4 — Configure the SQL Server connection

### 4.1 Identify the SQL Server instance

Open SSMS and check the server name used to connect.

| Installation | Example server name |
|---|---|
| Default local SQL Server instance | localhost |
| SQL Server Express | .\SQLEXPRESS |
| LocalDB | (localdb)\MSSQLLocalDB |

The following example assumes a local default SQL Server instance with Windows Authentication.

### 4.2 Create appsettings.json

Right-click the project → Add → New Item → JSON File (or text file named appsettings.json).

File: **appsettings.json**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EmployeeManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Select appsettings.json in Solution Explorer and set its **Copy to Output Directory** property to **Copy if newer**. This makes the file available in the compiled application's directory.

Alternatively, edit the project file by adding this item group inside the Project element:

```xml
<ItemGroup>
  <None Update="appsettings.json">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

### Connection string explanation

| Parameter | Meaning |
|---|---|
| Server=localhost | SQL Server instance |
| Database=EmployeeManagementDb | Target database name |
| Trusted_Connection=True | Uses Windows Authentication |
| TrustServerCertificate=True | Bypasses normal server certificate validation for local development |

For SQL Server Express, the JSON connection string is:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=EmployeeManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Change the server name to match the SSMS connection. Windows authentication uses the executing user's Windows identity, which needs permission to create the database and apply migrations.

Use TrustServerCertificate=True only for an isolated local development environment. Production environments should use properly validated server certificates and a secure configuration mechanism.

## Step 5 — Create the DbContext

Right-click Data → Add → Class.

Name: `AppDbContext.cs`

File: **Data/AppDbContext.cs**

```csharp
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EmployeeManagement.Data;

public class AppDbContext : DbContext
{
    public DbSet<Employee> Employees { get; set; } = null!;

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var outputDirectory = Path.GetDirectoryName(
                typeof(AppDbContext).Assembly.Location)!;

            var configuration = new ConfigurationBuilder()
                .SetBasePath(outputDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection was not found.");

            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}
```

### What is DbContext?

DbContext is an EF Core class that represents a unit of work between the application and database.

It is responsible for:

- Configuring the model and database provider.
- Executing database queries.
- Mapping returned data to C# objects.
- Tracking changes to entities.
- Persisting pending changes.

```text
Employee objects -> AppDbContext -> SQL Server provider -> SQL Server
                        |
                        +-- Query execution
                        +-- Change tracking
                        +-- Mapping
                        +-- SaveChanges()
```

### What is DbSet?

```csharp
public DbSet<Employee> Employees { get; set; } = null!;
```

DbSet<Employee> represents a queryable set of Employee entities. The Employees property also establishes the conventional table name in this example.

| Operation | Example |
|---|---|
| Retrieve all | context.Employees.ToList() |
| Find by primary key | context.Employees.Find(id) |
| Prepare insertion | context.Employees.Add(employee) |
| Prepare deletion | context.Employees.Remove(employee) |
| Persist pending changes | context.SaveChanges() |

### What is OnConfiguring?

OnConfiguring supplies database configuration to the context. In this example, it reads appsettings.json and calls UseSqlServer to select the provider and connection string.

The context has an implicit parameterless constructor. This makes it possible for both the console application and the EF Core migration tools to instantiate it using the same configuration.

The configuration is read from the directory containing the compiled AppDbContext assembly, so ensure appsettings.json is copied there. The standard .NET 10 console template enables implicit using directives, including System and System.IO.

## Step 6 — Prepare Program.cs

Open **Program.cs** and replace its content:

```csharp
using EmployeeManagement.Data;

using var context = new AppDbContext();

Console.WriteLine("Employee Management - EF Core");
Console.WriteLine($"Database: {context.Database.ProviderName}");
```

The using statement disposes the context when execution completes. This minimal program does not create a database or insert data; the migration commands handle database creation.

Build the solution using **Ctrl + Shift + B**. Confirm that there are no compilation errors.

## Step 7 — Create the first migration

### What is a migration?

A migration is a set of versioned schema-change instructions that EF Core generates by comparing the current model with the previous model snapshot.

```text
Employee.cs + AppDbContext
          |
          v
Add-Migration InitialCreate
          |
          v
Migration files are generated
          |
          v
Review Up(), Down() and model snapshot
```

### Open Package Manager Console

In Visual Studio:

Tools → NuGet Package Manager → Package Manager Console

Ensure the startup project is EmployeeManagement and the Default project dropdown in Package Manager Console is also EmployeeManagement.

Execute:

```powershell
Add-Migration InitialCreate
```

Expected: Build succeeds and a Migrations folder appears.

At this point, EF Core has generated migration files but has not applied the migration to SQL Server.

### Understand the generated files

```text
Migrations/
├── <timestamp>_InitialCreate.cs
├── <timestamp>_InitialCreate.Designer.cs
└── AppDbContextModelSnapshot.cs
```

| File | Responsibility |
|---|---|
| InitialCreate.cs | Schema changes, including creating the Employees table and unique index |
| InitialCreate.Designer.cs | Migration metadata |
| AppDbContextModelSnapshot.cs | Current EF Core model snapshot for later comparisons |

Open InitialCreate.cs. Examine:

- Up(): applies the migration's schema changes.
- Down(): reverses those changes. Reversal can remove objects and data, so review it carefully.

The generated Up method should create Employees with the mapped properties, a primary key and a unique Email index.

## Step 8 — Apply the migration

In the same Package Manager Console, execute:

```powershell
Update-Database
```

EF Core connects to SQL Server, creates EmployeeManagementDb if it does not exist and applies the pending migration.

Expected success messages vary by version but typically include the name of the migration being applied and completion without errors.

### Add-Migration vs Update-Database

| Command | Effect |
|---|---|
| Add-Migration InitialCreate | Generates migration instructions and updates model snapshot |
| Update-Database | Executes pending migration commands against the selected database |

## Step 9 — Verify the database in SSMS

1. Open SQL Server Management Studio.
2. Connect to the same server instance configured in appsettings.json.
3. Right-click Databases → Refresh.
4. Expand EmployeeManagementDb → Tables.

Expected result:

```text
EmployeeManagementDb/
└── Tables/
    ├── dbo.Employees
    └── dbo.__EFMigrationsHistory
```

__EFMigrationsHistory records migrations that EF Core has applied.

Right-click Employees → Design to inspect column data types, lengths and the primary key. Inspect Indexes to locate the unique Email index.

Run the following queries in a new query window:

```sql
USE EmployeeManagementDb;
GO

SELECT * FROM dbo.Employees;

SELECT * FROM dbo.__EFMigrationsHistory;

EXEC sp_help 'dbo.Employees';
```

Expected:

- Employees exists but contains no records.
- Migration history contains the InitialCreate migration.
- Employee columns have the types and constraints described earlier.

**Checkpoint:** The database schema has been created from the C# model using EF Core migrations.

## Step 10 — Verify data insertion and retrieval (optional practical extension)

Replace Program.cs with:

```csharp
using System.ComponentModel.DataAnnotations;
using EmployeeManagement.Data;
using EmployeeManagement.Models;

using var context = new AppDbContext();

var employee = new Employee
{
    Name = "Arun Kumar",
    Email = "arun@example.com",
    Department = "IT",
    Salary = 45000m
};

var validationResults = new List<ValidationResult>();

bool isValid = Validator.TryValidateObject(
    employee,
    new ValidationContext(employee),
    validationResults,
    validateAllProperties: true);

if (!isValid)
{
    foreach (var error in validationResults)
    {
        Console.WriteLine(error.ErrorMessage);
    }
    return;
}

if (!context.Employees.Any(e => e.Email == employee.Email))
{
    context.Employees.Add(employee);
    context.SaveChanges();
    Console.WriteLine($"Employee saved. ID: {employee.Id}");
}
else
{
    Console.WriteLine("Employee email already exists.");
}

Console.WriteLine("Employees:");

foreach (var item in context.Employees.ToList())
{
    Console.WriteLine(
        $"{item.Id} | {item.Name} | {item.Email} | " +
        $"{item.Department} | {item.Salary:F2}");
}
```

Press Ctrl + F5.

Sample output when run against the empty database:

```text
Employee saved. ID: 1
Employees:
1 | Arun Kumar | arun@example.com | IT | 45000.00
```

Verify in SSMS:

```sql
SELECT * FROM dbo.Employees;
```

The application-level duplicate check keeps the demo repeatable. The database's unique index remains necessary to enforce uniqueness under concurrent operations. Production code should also handle database update exceptions and concurrency appropriately.

### How insertion works

```text
Create Employee object
         |
         v
Validate properties using Validator
         |
         v
Add() -> entity state Added
         |
         v
SaveChanges() -> INSERT command
         |
         v
SQL Server stores the row
         |
         v
EF Core populates the generated Id
```

## Step 11 — Modify the model and create a second migration (optional)

Add this property inside Employee.cs:

```csharp
[StringLength(20)]
public string? PhoneNumber { get; set; }
```

The nullable property allows existing employee rows to remain valid.

Build the project. In Package Manager Console execute:

```powershell
Add-Migration AddEmployeePhoneNumber
```

Review the generated Up method: it should add a nullable PhoneNumber column with maximum length 20.

Then execute:

```powershell
Update-Database
```

Refresh the Employees table in SSMS. Run:

```sql
SELECT Id, Name, Email, Department, Salary, PhoneNumber
FROM dbo.Employees;
```

The new column should exist and previously inserted rows should remain.

## Final project structure

```text
EmployeeManagement/
├── Models/
│   └── Employee.cs
├── Data/
│   └── AppDbContext.cs
├── Migrations/
│   ├── <timestamp>_InitialCreate.cs
│   ├── <timestamp>_InitialCreate.Designer.cs
│   ├── AppDbContextModelSnapshot.cs
│   └── (additional migration files, if Step 11 completed)
├── appsettings.json
├── Program.cs
└── EmployeeManagement.csproj
```

## Troubleshooting

| Problem | What to check |
|---|---|
| Add-Migration is not recognized | Open Visual Studio Package Manager Console and verify EF Core Tools is installed. |
| Build failed | Build the project and correct compilation errors before creating a migration. |
| Unable to create DbContext | Verify context class, package versions and configuration file copying. |
| appsettings.json not found | Set Copy to Output Directory to Copy if newer and rebuild. |
| Cannot connect to SQL Server | Confirm SQL Server is running and use the same instance name as SSMS. |
| Login failed or permission denied | Confirm the authentication method and database creation permissions. |
| Database exists but table is missing | Check the configured database, review migrations and execute Update-Database. |
| Duplicate email error | Use a unique email; the unique database index enforces uniqueness. |

---

Practical assumptions: SQL Server is already installed and accessible through SSMS. Visual Studio 2026 and .NET 10 are available. The example uses Windows Authentication for a local development database. The expected outputs describe normal execution; they have not been verified by running the lab against the participant's SQL Server instance.

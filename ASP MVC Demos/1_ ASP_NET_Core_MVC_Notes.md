# ASP.NET Core MVC (.NET 10) — Step-by-Step Practical Tutorial

- **Development environment:** Visual Studio 2026
- **Framework:** .NET 10 LTS
- **Language:** C# 14
- **Project name:** CourseDesk.Mvc
- **Application:** Training Course Catalog and Enrollment Portal

We will develop a single application continuously, introducing one MVC concept at a time. After completing each iteration, we will execute the application, observe the output and understand how it works before proceeding to the next concept.

.NET 10 is a Long-Term Support release, and Visual Studio 2026 supports both .NET 10 and C# 14.

## 1. What is MVC?

MVC stands for Model–View–Controller.

It is an architectural pattern that separates application data, user interface and request-handling responsibilities.

| Component | Responsibility | CourseDesk example |
| --- | --- | --- |
| Model | Represents application data and associated rules | Course name, duration, fee |
| View | Displays information to the user | Course listing web page |
| Controller | Processes incoming HTTP requests | Retrieves courses and selects a view |

#### Why do we need separation?

Without MVC, request processing, business logic, data manipulation and HTML generation might all be written in one place.

With MVC:
- UI changes can be made independently.
- Controllers can be unit tested.
- Models can be reused.
- Application maintenance becomes easier.
- Multiple developers can work on different components.

## Iteration 1 — Create the ASP.NET Core MVC project

### 2. Prerequisites

Open Visual Studio Installer and ensure the following workload is installed:
- ASP.NET and web development
- .NET 10 SDK

You can also verify the installed SDK using Command Prompt.

```bat
dotnet --list-sdks
```

Expected output will include a version beginning with 10.0.

#### 2.1 Create a new project

#### Step 1

Open Visual Studio 2026.

Select Create a new project.

#### Step 2 — Choose the correct project template

Search for:
ASP.NET Core Web App

ASP.NET Core Web App (Model-View-Controller)
C# · Web · MVC — **Select this template**

ASP.NET Core Web App (Razor Pages)
Page-oriented web application

ASP.NET Core Web API
HTTP API endpoints

Blazor Web App
Interactive component-based applications

Select ASP.NET Core Web App (Model-View-Controller) and click Next. This is the template Microsoft provides for controller-and-view-based MVC applications.

#### Step 3 — Configure your project

| Setting | Value |
| --- | --- |
| Project name | CourseDesk.Mvc |
| Solution name | CourseDesk |
| Location | C:\Training\DotNet10 |
| Place solution and project in the same directory | Unchecked |

Click Next.

#### Step 4 — Additional information

| Configuration | Selection |
| --- | --- |
| Framework | .NET 10.0 |
| Authentication type | None |
| Configure for HTTPS | Checked |
| Enable container support | Unchecked |
| Do not use top-level statements | Unchecked |
| Enlist in Aspire orchestration | Unchecked, if displayed |

Click Create.

#### 2.2 Execute the default application

Press:

```text
Ctrl + F5
```

This executes the application without attaching the debugger.

Alternatively:

```text
F5
```

This starts the application with debugging enabled.

The default home page should open in your browser.

### 3. Understanding the MVC project structure

```text
Solution 'CourseDesk'
└── CourseDesk.Mvc
    ├── Dependencies
    ├── Properties
    │   └── launchSettings.json
    ├── wwwroot
    │   ├── css/
    │   ├── js/
    │   ├── lib/
    │   └── favicon.ico
    ├── Controllers
    │   └── HomeController.cs
    ├── Models
    │   └── ErrorViewModel.cs
    ├── Views
    │   ├── Home/
    │   ├── Shared/
    │   ├── _ViewImports.cshtml
    │   └── _ViewStart.cshtml
    ├── appsettings.json
    ├── appsettings.Development.json
    └── Program.cs
```

#### 3.1 File and folder responsibilities

| File or folder | Purpose |
| --- | --- |
| `Controllers` | Receives and processes HTTP requests |
| `Models` | Contains application data models and input models |
| `Views` | Contains Razor view files |
| `Views/Home` | Views associated with HomeController |
| `Views/Shared` | Common views, layouts and partial views |
| `wwwroot` | Public static files such as CSS, JavaScript and images |
| `Properties/launchSettings.json` | Local development launch profiles, URLs and environment settings |
| `Program.cs` | Application entry point and application configuration |
| `appsettings.json` | Common application configuration |
| `appsettings.Development.json` | Development-specific configuration overrides |
| `_Layout.cshtml` | Common HTML structure, header, footer and navigation |
| `_ViewImports.cshtml` | Common Razor imports and Tag Helper registration |
| `_ViewStart.cshtml` | Common initialization for MVC views, including layout selection |
| `_ValidationScriptsPartial.cshtml` | Client-side validation script references |
| `ErrorViewModel.cs` | Model used to display error information |
| `.csproj` | Target framework, SDK and project dependencies |
| `Dependencies` | Displays framework references, packages and other dependencies |

#### 3.2 Understanding the project file

Right-click the CourseDesk.Mvc project → Edit Project File.

The basic project file will look similar to:

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

</Project>
```

| Element | Meaning |
| --- | --- |
| `Microsoft.NET.Sdk.Web` | Indicates an ASP.NET Core web project |
| `net10.0` | Targets .NET 10 |
| `Nullable` | Enables nullable reference type analysis |
| `ImplicitUsings` | Automatically imports commonly used namespaces |

#### 3.3 Understanding Program.cs

Open Program.cs.

A typical .NET 10 MVC template contains:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
```

#### Line-by-line explanation

| Code | Responsibility |
| --- | --- |
| `WebApplication.CreateBuilder(args)` | Creates the application builder |
| `AddControllersWithViews()` | Registers services required by MVC |
| `builder.Build()` | Constructs the web application |
| `UseExceptionHandler()` | Handles errors outside the Development environment |
| `UseHsts()` | Enables HTTP Strict Transport Security behavior |
| `UseHttpsRedirection()` | Redirects HTTP requests to HTTPS |
| `UseRouting()` | Determines the matching endpoint |
| `UseAuthorization()` | Applies authorization rules |
| `MapStaticAssets()` | Configures endpoints for static resources |
| `MapControllerRoute()` | Defines conventional MVC routing |
| `app.Run()` | Starts the application |

MapStaticAssets() is available in modern ASP.NET Core versions, including .NET 10, and enables optimizations such as asset fingerprinting and build-time compression.

#### Understand the default route

```text
"{controller=Home}/{action=Index}/{id?}"
```

```text
/Courses/Details/101
   │       │     └── Parameter: id = 101
   │       └──────── Action: Details()
   └──────────────── Controller: CoursesController
```

| URL | Controller | Action |
| --- | --- | --- |
| `/` | HomeController | Index |
| `/Home` | HomeController | Index |
| `/Home/Privacy` | HomeController | Privacy |
| `/Courses` | CoursesController | Index |
| `/Courses/Details/101` | CoursesController | Details |

## Iteration 2 — Understanding Controller and Action

### 4. Create the first controller

#### Step 1

In Solution Explorer:
1. Right-click the Controllers folder.
2. Select Add → Controller.
3. Choose MVC Controller - Empty.
4. Click Add.
5. Enter the name CoursesController.cs.

**File:** `Controllers/CoursesController.cs`

Replace its contents with:

```csharp
using Microsoft.AspNetCore.Mvc;

namespace CourseDesk.Mvc.Controllers;

public class CoursesController : Controller
{
    public IActionResult Index()
    {
        return Content("Welcome to CourseDesk Training Portal");
    }
}
```

#### 4.1 Understanding the code

| Code | Meaning |
| --- | --- |
| `using Microsoft.AspNetCore.Mvc` | Imports MVC classes |
| `CoursesController` | Controller responsible for training courses |
| `: Controller` | Inherits MVC controller functionality |
| `Index()` | Public controller action method |
| `IActionResult` | Represents the result of an MVC action |
| `Content()` | Returns a plain-text response |

#### What is an action?

An action is a controller method that can handle a matching HTTP request.

In this example:

```csharp
public IActionResult Index()
```

is the action.

#### 4.2 Execute the application

Press Ctrl + F5.

Append the following path to your actual localhost URL:

```text
/Courses/Index
```

#### Expected output

```text
https://localhost:7001/Courses/Index
```

```text
Welcome to CourseDesk Training Portal
```

Your actual localhost port is assigned by Visual Studio and may differ from 7001.

#### How does it work?

```text
Browser: GET /Courses/Index
    ↓
ASP.NET Core Routing
    ↓
CoursesController.Index()
    ↓
ContentResult
    ↓
Plain-text response
```

At this stage, we have implemented only the Controller. There is no custom Model or View yet.

## Iteration 3 — Understanding Views and Razor syntax

### 5. What is a View?

A View is responsible for presenting information as HTML.

ASP.NET Core MVC uses files with the .cshtml extension for Razor views.

CSHTML allows us to combine:
- HTML
- C#
- Razor syntax
- Tag Helpers

#### 5.1 Change the controller

Open Controllers/CoursesController.cs.

Replace the Index() action with:

```csharp
public IActionResult Index()
{
    return View();
}
```

#### What changed?

| Previous implementation | New implementation |
| --- | --- |
| return Content(...) | return View() |
| Returns text | Renders HTML using a Razor view |
| No view file needed | Requires a corresponding .cshtml file |

#### 5.2 Create the view

1. Right-click the Views folder.
2. Select Add → New Folder.
3. Name the folder Courses.
4. Right-click Views/Courses.
5. Select Add → New Item.
6. Choose Razor View - Empty, if available.
7. Enter Index.cshtml.
Do not choose Razor Page at this stage.

**File:** `Views/Courses/Index.cshtml`

```cshtml
@{
    ViewData["Title"] = "Training Courses";

    string portalName = "CourseDesk";

    int availableCourses = 3;
}

<h1>Welcome to @portalName</h1>

<p>Explore our corporate training programs.</p>

<p>Available courses: @availableCourses</p>

<p>Server time: @DateTime.Now.ToString("dd-MM-yyyy HH:mm")</p>
```

#### 5.3 Understand Razor syntax

| Syntax | Purpose |
| --- | --- |
| `@` | Transitions from HTML into C# |
| `@{ ... }` | Executes a C# code block |
| `@portalName` | Displays a C# variable |
| `@DateTime.Now` | Executes a .NET expression |
| `@if` | Conditional rendering |
| `@foreach` | Repeated HTML rendering |
| `@model` | Declares the view's model type |

#### Expected output

```text
Welcome to CourseDesk
Explore our corporate training programs.

Available courses: 3
Server time: 30-12-2026 09:30 (illustrative)
```

#### 5.4 How does MVC identify the view file?

When the Index() action of CoursesController returns View(), MVC looks for the matching view using naming conventions.

```text
Views/Courses/Index.cshtml
```

If it is not found, MVC also searches shared view locations.

```text
/Courses/Index
    ↓
CoursesController.Index()
    ↓
return View()
    ↓
Views/Courses/Index.cshtml
    ↓
Razor generates HTML
    ↓
Browser displays HTML
```

> **Important:** Razor C# code executes on the server. The browser receives the generated HTML, not the original Razor source code.

## Iteration 4 — ViewBag and ViewData

### 6. Why do we need ViewBag and ViewData?

Suppose the controller knows:
- The portal name.
- The department name.
- The number of available courses.
- A welcome message.
We want the controller to pass this information to the view.

Two lightweight mechanisms for doing this are:
- ViewBag
- ViewData

#### 6.1 Implement ViewBag and ViewData

**File:** `Controllers/CoursesController.cs`

Replace the Index() method.

```csharp
public IActionResult Index()
{
    ViewBag.PortalName = "CourseDesk Training Portal";

    ViewBag.AvailableCourses = 3;

    ViewData["Department"] = "Corporate Learning";

    ViewData["Message"] = "Upgrade your technical skills.";

    return View();
}
```

**File:** `Views/Courses/Index.cshtml`

Replace the entire view.

```cshtml
@{
    ViewData["Title"] = "Courses";
}

<h1>@ViewBag.PortalName</h1>

<h3>@ViewData["Department"]</h3>

<p>@ViewData["Message"]</p>

<p>Available courses: @ViewBag.AvailableCourses</p>
```

#### Expected output

```text
CourseDesk Training Portal
Corporate Learning
Upgrade your technical skills.
Available courses: 3
```

#### 6.2 What is ViewBag?

ViewBag provides dynamic properties for passing small amounts of data from a controller to its view.

#### Controller

```csharp
ViewBag.Trainer = "Gopinath";
```

#### View

```cshtml
<p>Trainer: @ViewBag.Trainer</p>
```

#### Characteristics

- Uses dynamic properties.
- No predefined model class is required.
- Property checking occurs at runtime.
- Suitable for small amounts of supplementary information.
- Does not persist across separate requests.

#### 6.3 What is ViewData?

ViewData is a dictionary-like mechanism using string keys and object values.

#### Controller

```csharp
ViewData["CourseName"] = "ASP.NET Core MVC";
ViewData["Duration"] = 5;
```

#### View

```cshtml
<p>Course: @ViewData["CourseName"]</p>

<p>Duration: @ViewData["Duration"] days</p>
```

When performing typed operations, casting may be required.

```csharp
int duration = (int)ViewData["Duration"]!;
```

ViewBag and ViewData use the same underlying view-data collection, although their access syntax differs.

#### 6.4 How are ViewBag and ViewData related?

Try the following experiment.

#### Controller

```csharp
ViewBag.Trainer = "Gopinath";

ViewData["Location"] = "Coimbatore";
```

#### View

```cshtml
<p>@ViewData["Trainer"]</p>

<p>@ViewBag.Location</p>
```

#### Output

```text
Gopinath
Coimbatore
```

Both access mechanisms can read the other mechanism's values.

## Iteration 5 — Implement Model and strongly typed View

### 7. Why do we need a Model?

Imagine we need the following information for every training course:
- Course ID
- Course name
- Category
- Duration
- Fee
Passing all of these through separate ViewBag properties becomes difficult to maintain.

Instead, we create a Model class.

# CourseDesk — ASP.NET Core MVC (.NET 10)

## Continuation tutorial: TempData, Razor Pages, Layouts and Debugging

**IDE:** Visual Studio 2026  
**Existing project:** CourseDesk.Mvc  
**Approach:** Continue the existing course enrollment application iteratively.

---

## 13. TempData and the Post-Redirect-Get pattern

Suppose a participant submits a valid enrollment form. We want to redirect them to the course listing page and display a success message.

ViewBag and ViewData cannot preserve their values across this redirect because the browser makes a new HTTP request.

**TempData** carries small amounts of temporary information across requests. ASP.NET Core uses a cookie-based TempData provider by default. Values are normally marked for removal after reading and removed at the end of the request.

### 13.1 Implement TempData

Replace the POST Enroll action in `Controllers/CoursesController.cs` with:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Enroll(EnrollmentInput enrollment)
{
    var course = Courses.FirstOrDefault(
        c => c.Id == enrollment.CourseId);

    if (course == null)
    {
        return NotFound();
    }

    ViewBag.CourseName = course.Name;

    if (!ModelState.IsValid)
    {
        return View(enrollment);
    }

    decimal totalFee = course.Fee * enrollment.Seats;

    TempData["SuccessMessage"] =
        $"Thank you, {enrollment.ParticipantName}! " +
        $"Your request for {course.Name} was received. " +
        $"Total fee: ₹{totalFee:N2}";

    return RedirectToAction(nameof(Index));
}
```

The fee is calculated using server-side course information rather than trusting a price submitted by the browser.

### 13.2 Display the confirmation

Open `Views/Courses/Index.cshtml`. Add the following code immediately after the main heading:

```cshtml
@if (TempData["SuccessMessage"] is string message)
{
    <div class="alert alert-success">
        @message
    </div>
}
```

### 13.3 Execute and verify

1. Open course 101.
2. Click Enroll Now.
3. Enter a valid name and email.
4. Enter two seats.
5. Submit the enrollment.

Sample expected output (assuming the course fee is ₹5,000 per seat):

> Thank you, Arun Kumar! Your request for ASP.NET Core MVC was received. Total fee: ₹10,000.00

The browser is now on the Courses listing page. Refresh it. The success message should disappear after the normal TempData read.

### 13.4 Understand the PRG pattern

PRG means **Post-Redirect-Get**.

```text
GET /Courses/Enroll/101
        |
        v
Display enrollment form
        |
        v
POST /Courses/Enroll
        |
        v
Model binding and validation
        |
        v
Store success message in TempData
        |
        v
HTTP 302 redirect
        |
        v
GET /Courses/Index
        |
        v
Display course listing and confirmation
```

Without PRG, refreshing a page returned directly by a POST may prompt the browser to resubmit the form. With PRG, refreshing the resulting GET page does not normally resubmit the POST. PRG alone does not prevent every duplicate submission; production systems also need appropriate duplicate-request handling.

## 14. ViewBag vs ViewData vs TempData

| Feature | ViewBag | ViewData | TempData |
|---|---|---|---|
| Type | Dynamic | Dictionary-like | Temporary dictionary-like storage |
| Syntax | `ViewBag.Message` | `ViewData["Message"]` | `TempData["Message"]` |
| Same request | Yes | Yes | Yes |
| Across redirect | No | No | Yes |
| Compile-time type safety | Limited | Limited | Limited |
| Casting | Usually not explicit | For typed operations | For typed operations |
| Typical use | Page headings | Supplementary view information | Success/status messages |

### 14.1 Data lifetime

```text
Request A: Controller -> View
           ViewBag    -> Available
           ViewData   -> Available
           TempData   -> Available

Request B: After redirect
           ViewBag    -> Previous value unavailable
           ViewData   -> Previous value unavailable
           TempData   -> Available if retained and not consumed
```

ViewBag and ViewData share underlying view data within the current request.

### 14.2 TempData.Peek and TempData.Keep

Normal read marks the value for removal at request completion:

```csharp
var message = TempData["SuccessMessage"];
```

Peek reads without marking for removal:

```csharp
var message = TempData.Peek("SuccessMessage");
```

Keep preserves a previously read value for another request:

```csharp
var message = TempData["SuccessMessage"];
TempData.Keep("SuccessMessage");
```

---

## Iteration 11 — Razor Pages

## 15. Razor syntax vs Razor View vs Razor Pages

| Concept | Meaning |
|---|---|
| Razor syntax | Syntax used to mix HTML and C# |
| Razor View | MVC view rendered by a controller action |
| Razor Pages | Page-oriented programming model with page handlers |

Both MVC views and Razor Pages use `.cshtml` files. A Razor Page begins with the `@page` directive and can handle HTTP requests through its PageModel instead of a separate controller action.

```text
MVC:        Browser -> CoursesController -> Action -> View.cshtml
Razor Page: Browser -> Page Endpoint -> PageModel.OnGet() -> Help.cshtml
```

MVC and Razor Pages can coexist within the same ASP.NET Core project.

### 15.1 Enable Razor Pages

Open the existing `Program.cs`. Immediately after:

```csharp
builder.Services.AddControllersWithViews();
```

Add:

```csharp
builder.Services.AddRazorPages();
```

Before `app.Run()`, add:

```csharp
app.MapRazorPages().WithStaticAssets();
```

Sample Program.cs for the standard .NET 10 MVC template:

```csharp
var builder = WebApplication.CreateBuilder(args);

// Register MVC services
builder.Services.AddControllersWithViews();

// Register Razor Pages services
builder.Services.AddRazorPages();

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

// MVC routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Razor Pages routing
app.MapRazorPages()
    .WithStaticAssets();

app.Run();
```

Preserve existing customized configuration and routing. If the project uses a different static-file configuration, the essential Razor Pages mapping is `app.MapRazorPages();`.

| Statement | Responsibility |
|---|---|
| AddControllersWithViews() | Registers MVC services |
| AddRazorPages() | Registers Razor Pages services |
| MapControllerRoute() | Configures MVC routing |
| MapRazorPages() | Maps Razor Pages endpoints |

### 15.2 Create the Pages folder in Visual Studio 2026

1. Right-click the CourseDesk.Mvc project → Add → New Folder.
2. Name it `Pages`.
3. Right-click Pages → Add → New Item.
4. Search for Razor Page and select **Razor Page - Empty**, if available.
5. Name the file `Help.cshtml`.
6. Click Add.

If the template generates the associated code-behind file, use it. Otherwise, add a C# class file manually named `Help.cshtml.cs`. If the Razor Page template is unavailable, create the .cshtml file using a Razor View or text file template and supply all the content below.

**Correction for the existing screenshot:** the empty class file `HelpModel.cshtml.cs` is not a complete Razor Page. Rename it to `Help.cshtml.cs` (or delete and recreate it if empty), replace the class content, and create the separate UI file `Help.cshtml`.

```text
CourseDesk.Mvc/
├── Controllers/
├── Models/
├── Pages/
│   ├── Help.cshtml       # UI
│   └── Help.cshtml.cs    # C# PageModel
├── Views/
└── Program.cs
```

### 15.3 Create the PageModel

File: `Pages/Help.cshtml.cs`

```csharp
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CourseDesk.Mvc.Pages;

public class HelpModel : PageModel
{
    public string SupportEmail { get; set; } = string.Empty;

    public string WorkingHours { get; set; } = string.Empty;

    public void OnGet()
    {
        SupportEmail = "training@example.com";

        WorkingHours = "Monday - Friday, 9 AM to 6 PM";
    }
}
```

| Code | Responsibility |
|---|---|
| PageModel | Framework base class for Razor Page logic |
| HelpModel | Handles the Help page |
| OnGet() | Executes for an HTTP GET request |
| SupportEmail | Data exposed to the page |
| WorkingHours | Additional page information |
| string.Empty | Initializes an empty string |

When the request arrives, OnGet initializes both properties. The Razor rendering engine can then read the property values through the Model object.

### 15.4 Create the Razor Page

File: `Pages/Help.cshtml`

```cshtml
@page
@model CourseDesk.Mvc.Pages.HelpModel

@{
    ViewData["Title"] = "Training Help";

    Layout = "/Views/Shared/_Layout.cshtml";
}

<h1>Training Help</h1>

<p>Contact our training support team.</p>

<p>Email: @Model.SupportEmail</p>

<p>Working Hours: @Model.WorkingHours</p>
```

| Syntax | Purpose |
|---|---|
| @page | Makes the file a directly routable Razor Page |
| @model | Associates the UI with the PageModel |
| @{} | Server-side C# block |
| ViewData["Title"] | Sets the title |
| Layout | Reuses the MVC shared layout |
| @Model.SupportEmail | Reads the email property |
| @Model.WorkingHours | Reads the working hours property |

### 15.5 Execute the Razor Page

1. Save all files (Ctrl + Shift + S).
2. Build (Ctrl + Shift + B).
3. Start the app (F5 or Ctrl + F5).
4. Append `/Help` to the actual browser URL (for example, `https://localhost:7123/Help`).

Expected output:

```text
Training Help
Contact our training support team.
Email: training@example.com
Working Hours: Monday - Friday, 9 AM to 6 PM
```

Notice that we did not create a HelpController. The page is served directly through the Razor Pages endpoint.

### 15.6 Razor Pages handlers

| Handler | Purpose |
|---|---|
| OnGet() | Process GET requests |
| OnPost() | Process POST requests |
| OnGetAsync() | Asynchronous GET handler |
| OnPostAsync() | Asynchronous POST handler |

### 15.7 Extend Help with OnPost and model binding

**Scenario:** A participant wants to submit their name and describe a training problem.

Create `Pages/_ViewImports.cshtml`:

```cshtml
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

This enables Tag Helpers inside the Pages folder, which does not inherit the imports under Views.

Replace `Pages/Help.cshtml.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace CourseDesk.Mvc.Pages;

public class HelpModel : PageModel
{
    public string SupportEmail { get; set; }
        = "training@example.com";

    public string WorkingHours { get; set; }
        = "Monday - Friday, 9 AM to 6 PM";

    [BindProperty]
    [Required(ErrorMessage = "Please enter your name")]
    public string StudentName { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Please enter your issue")]
    public string Issue { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public void OnGet()
    {
        // Display the Help page
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Message = $"Thank you, {StudentName}. " +
                  $"Your issue has been received for this demo.";

        return Page();
    }
}
```

Replace `Pages/Help.cshtml`:

```cshtml
@page
@model CourseDesk.Mvc.Pages.HelpModel

@{
    ViewData["Title"] = "Training Help";
    Layout = "/Views/Shared/_Layout.cshtml";
}

<h1>Training Help</h1>

<p>Email: @Model.SupportEmail</p>
<p>Working Hours: @Model.WorkingHours</p>

<hr />

<h3>Raise a Support Request</h3>

<form method="post" asp-page="/Help">
    <div class="mb-3">
        <label asp-for="StudentName">Student Name</label>
        <input asp-for="StudentName" class="form-control" />
        <span asp-validation-for="StudentName"
              class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Issue">Describe your issue</label>
        <textarea asp-for="Issue" class="form-control"></textarea>
        <span asp-validation-for="Issue"
              class="text-danger"></span>
    </div>

    <button type="submit" class="btn btn-primary">
        Submit Request
    </button>
</form>

@if (!string.IsNullOrEmpty(Model.Message))
{
    <div class="alert alert-success mt-3">
        @Model.Message
    </div>
}
```

### 15.8 Test and understand model binding

Open /Help. Enter Student Name: Gopinath and Issue: Unable to access the course. Submit Request.

Expected confirmation: "Thank you, Gopinath. Your issue has been received for this demo."

Try submitting with an empty name or issue. ModelState.IsValid is false and the page displays validation errors.

```text
HTML form (StudentName, Issue)
      |
      v
HTTP POST /Help
      |
      v
ASP.NET Core Model Binding
      |
      v
[BindProperty] properties in HelpModel
      |
      v
Model validation -> OnPost()
      |
      v
return Page() -> Help.cshtml -> HTML response
```

| Code | Responsibility |
|---|---|
| [BindProperty] | Binds submitted values to C# properties |
| [Required] | Validates required input |
| ModelState.IsValid | Checks whether binding and validation succeeded |
| return Page() | Renders the current Razor Page |
| asp-for | Connects HTML inputs to model properties |
| asp-validation-for | Displays validation message |
| asp-page | Generates a link or form action for a Razor Page |

By default, BindProperty does not bind GET request values unless SupportsGet = true is specified. The form Tag Helper generates an antiforgery token for the POST form.

The support request is only a demonstration; no email or database persistence is implemented. This POST version returns the page directly for teaching purposes. PRG can be applied later to avoid resubmission prompts.

### 15.9 MVC and Razor Pages comparison

| Feature | MVC | Razor Pages |
|---|---|---|
| Logic class | Controller | PageModel |
| GET handling | GET action | OnGet() |
| POST handling | POST action | OnPost() |
| Return UI | return View() | return Page() |
| UI folder | Views | Pages |
| Routing convention | Controller/action | Page file path |
| Model binding, validation, layouts | Supported | Supported |

### 15.10 Common errors

| Error | Solution |
|---|---|
| /Help returns 404 | Verify @page, AddRazorPages, MapRazorPages and file path |
| HelpModel not found | Verify class name and namespace |
| PageModel not found | Add using Microsoft.AspNetCore.Mvc.RazorPages; |
| Form values empty | Verify BindProperty and asp-for |
| Tag Helpers not working | Create Pages/_ViewImports.cshtml |
| POST returns 400 | Check antiforgery token and cookie |
| Shared layout missing | Verify /Views/Shared/_Layout.cshtml |

---

## Iteration 12 — Layout, ViewImports and ViewStart

## 16. What is a Layout?

The layout defines the common structure shared across pages.

File: `Views/Shared/_Layout.cshtml`

The default template already contains this file. Find the navigation list, usually:

```html
<ul class="navbar-nav flex-grow-1">
```

Add these entries inside the existing list:

```cshtml
<li class="nav-item">
    <a class="nav-link text-dark"
       asp-controller="Courses"
       asp-action="Index">
        Courses
    </a>
</li>

<li class="nav-item">
    <a class="nav-link text-dark" asp-page="/Help">
        Help
    </a>
</li>
```

Both MVC course pages and Razor Help pages can now be accessed through the application navigation.

### 16.1 What is RenderBody?

Inside _Layout.cshtml, find:

```cshtml
@RenderBody()
```

This is where the selected view or page HTML content is inserted.

```text
_Layout.cshtml + Courses/Index.cshtml = Complete HTML page
```

### 16.2 Understanding _ViewImports.cshtml

File: `Views/_ViewImports.cshtml`

```cshtml
@using CourseDesk.Mvc
@using CourseDesk.Mvc.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

Purpose:

- Imports commonly used namespaces.
- Avoids repeating namespaces in every view.
- Enables MVC Tag Helpers.

After importing the Models namespace, simplify:

```cshtml
@model CourseDesk.Mvc.Models.Course
```

to:

```cshtml
@model Course
```

The directives apply to the Views folder hierarchy. For Pages, create a separate Pages/_ViewImports.cshtml (as in 15.7) or configure common imports at an appropriate shared location.

### 16.3 Understanding _ViewStart.cshtml

File: `Views/_ViewStart.cshtml`

```cshtml
@{
    Layout = "_Layout";
}
```

This specifies the default layout for MVC views. Course Index, Details and Enrollment views automatically use the layout. For Help, we explicitly assigned the MVC layout because it resides outside the Views hierarchy.

## 17. Final project structure

```text
CourseDesk.Mvc/
├── Controllers/
│   ├── HomeController.cs
│   └── CoursesController.cs
├── Models/
│   ├── ErrorViewModel.cs
│   ├── Course.cs
│   └── EnrollmentInput.cs
├── Views/
│   ├── Home/
│   ├── Courses/
│   │   ├── Index.cshtml
│   │   ├── Details.cshtml
│   │   └── Enroll.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _ValidationScriptsPartial.cshtml
│   │   └── Error.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── Pages/
│   ├── Help.cshtml
│   ├── Help.cshtml.cs
│   └── _ViewImports.cshtml
├── wwwroot/
├── Properties/
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
└── CourseDesk.Mvc.csproj
```

---

## Iteration 13 — Debugging the MVC application

## 18. Understand the request lifecycle using Visual Studio

Set a breakpoint inside the Details action:

```csharp
public IActionResult Details(int id)
{
    var course = Courses.FirstOrDefault(c => c.Id == id);

    if (course == null)
    {
        return NotFound();
    }

    return View(course);
}
```

1. Place the cursor on the first executable line.
2. Press F9 to create a breakpoint.
3. Press F5 to start debugging.
4. Open /Courses/Details/101.
5. Visual Studio pauses execution.
6. Hover over the id parameter.
7. Observe that its value is 101.
8. Press F10 to execute the next line.
9. Inspect the course object.
10. Press F5 to continue.

### Debugging shortcuts

| Shortcut | Purpose |
|---|---|
| F5 | Start or continue debugging |
| Ctrl + F5 | Execute without debugging |
| F9 | Toggle breakpoint |
| F10 | Step over |
| F11 | Step into |
| Shift + F11 | Step out |
| Shift + F5 | Stop debugging |
| Ctrl + Shift + B | Build solution |

### Second debugging scenario: POST Enroll

Set a breakpoint inside POST Enroll. Inspect in Locals or Watch:

```text
enrollment.CourseId
enrollment.ParticipantName
enrollment.Email
enrollment.Seats
ModelState.IsValid
TempData.Peek("SuccessMessage")
```

Inspect the TempData message after assignment; Peek avoids marking it for removal.

### Third debugging scenario: Razor Pages

Set breakpoints within OnGet and OnPost (for the empty OnGet handler, temporarily add an executable statement or break on the method entry if supported). Open /Help and observe OnGet. Continue execution, enter form values and submit. Observe OnPost and inspect StudentName, Issue, ModelState.IsValid and Message.

## 19. Complete MVC request lifecycle

```text
Browser HTTP request
      |
      v
ASP.NET Core / Kestrel
      |
      v
Middleware pipeline
      |
      v
Endpoint routing -> Controller and action selection
      |
      v
Model binding and validation
      |
      v
Controller action
      |
      v
Action result
      |
      +--> ViewResult -> Razor view engine -> Layout + View + Model -> HTML
      +--> RedirectToActionResult -> Redirect -> New browser request
      +--> ContentResult -> Text response
      +--> JsonResult -> JSON response
      +--> NotFoundResult -> HTTP 404
```

### 19.1 Different types of action results

| Result | Example | Purpose |
|---|---|---|
| ViewResult | `return View(model);` | Display HTML view |
| ContentResult | `return Content("Hello");` | Return plain text |
| JsonResult | `return Json(model);` | Return JSON |
| NotFoundResult | `return NotFound();` | HTTP 404 |
| BadRequestResult | `return BadRequest();` | HTTP 400 |
| RedirectToActionResult | `return RedirectToAction("Index");` | Redirect to another action |
| OkObjectResult | `return Ok(model);` | HTTP 200 with data |

## 20. Important ASP.NET Core concepts covered

| Concept | Where implemented |
|---|---|
| MVC architecture | Complete CourseDesk project |
| Conventional routing | Program.cs |
| Controller | CoursesController.cs |
| Action methods | Index, Details, Enroll |
| Razor syntax | All .cshtml views |
| ViewBag | Portal name and course name |
| ViewData | Department and page title |
| TempData | Enrollment confirmation |
| Strongly typed model | Course.cs |
| Strongly typed view | Index and Details |
| Input model | EnrollmentInput.cs |
| Route binding | Details(int id) |
| Query string binding | Index(string? search) |
| Complex object binding | Enroll(EnrollmentInput enrollment) |
| HTTP GET and POST | Enrollment actions |
| Data Annotations | EnrollmentInput |
| ModelState | POST enrollment validation |
| Tag Helpers | Forms, links, inputs, validation |
| Antiforgery validation | POST action |
| Post-Redirect-Get | Successful enrollment |
| Razor Pages | Help.cshtml |
| PageModel | Help.cshtml.cs |
| BindProperty | Help support form |
| Layout | _Layout.cshtml |
| View imports | _ViewImports.cshtml |
| View initialization | _ViewStart.cshtml |
| Debugging | Visual Studio breakpoints |

These are fundamental ASP.NET Core capabilities supported by .NET 10, not features introduced exclusively in .NET 10.

## 21. Application testing checklist

- [ ] Project builds successfully — Ctrl + Shift + B
- [ ] Default home page opens — /
- [ ] Course listing displays three courses — /Courses
- [ ] Course details display correctly — /Courses/Details/101
- [ ] Invalid course returns 404 — /Courses/Details/999
- [ ] Search filters the course list — /Courses?search=SQL
- [ ] Enrollment form opens — /Courses/Enroll/101
- [ ] Empty name is rejected
- [ ] Invalid email is rejected
- [ ] Invalid seat count is rejected — 0 or 6
- [ ] Valid enrollment redirects
- [ ] Success message disappears after refresh
- [ ] Help Razor Page opens — /Help
- [ ] Shared Courses and Help navigation works
- [ ] Extended Help form shows confirmation
- [ ] Extended Help form rejects missing required values

## 22. Recommended next implementation

| Next iteration | Topic |
|---|---|
| 14 | Partial Views |
| 15 | View Components |
| 16 | Dependency Injection |
| 17 | Service layer and interfaces |
| 18 | Entity Framework Core 10 |
| 19 | SQL Server integration |
| 20 | CRUD operations |
| 21 | Asynchronous controller actions |
| 22 | Configuration and Options pattern |
| 23 | Filters and middleware |
| 24 | Logging and error handling |
| 25 | Authentication and role-based authorization |
| 26 | Unit and integration testing |

**Lab scope:** CourseDesk intentionally uses hardcoded course data and simulates enrollment and support confirmations. It does not save requests to a database or send emails. The examples target the standard .NET 10 MVC template but were not compiled or executed in Visual Studio 2026 for this export. This continuation assumes the existing course and enrollment code from earlier iterations.


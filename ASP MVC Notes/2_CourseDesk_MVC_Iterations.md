# ASP.NET Core MVC (.NET 10) — Step-by-Step Practical Notes
## Iterations 7–9: Query String Model Binding, HTML Forms and Model Validation

**Project:** CourseDesk.Mvc  
**IDE:** Visual Studio 2026  
**Framework:** .NET 10  
**Language:** C#  

Continue the existing CourseDesk MVC project. Complete each iteration, run the application and check the output before moving to the next one.

## 1. Prerequisites and starting state

The earlier iterations should already contain a Course model, an in-memory list of courses, a CoursesController and strongly typed Index and Details views.

Open the existing solution in Visual Studio.

```text
CourseDesk.Mvc/
├── Controllers/
│   └── CoursesController.cs
├── Models/
│   ├── Course.cs
│   └── EnrollmentInput.cs       ← Create in Iteration 8
├── Views/
│   ├── Courses/
│   │   ├── Index.cshtml
│   │   ├── Details.cshtml
│   │   └── Enroll.cshtml       ← Create in Iteration 8
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   └── _ValidationScriptsPartial.cshtml
│   └── _ViewImports.cshtml
└── Program.cs
```

Check that your existing course model has the properties used by these examples: Id, Name, Category, DurationDays and Fee. If your earlier model uses different property names (for example Duration instead of DurationDays), retain those names and adjust the optional view examples accordingly.

The examples assume the existing Courses collection contains these records:

| Id | Name | Category | Duration (days) | Fee (INR) |
|---:|---|---|---:|---:|
| 101 | ASP.NET Core MVC | Web Development | 5 | 5,000 |
| 102 | SQL Server | Database | 3 | 3,000 |
| 103 | Azure DevOps | Cloud | 4 | 4,500 |

The collection is in memory; no database or persistent enrollment storage is introduced.

### Verify MVC configuration

In Program.cs, verify the MVC service registration and conventional route already exist. Do not duplicate them:

```csharp
builder.Services.AddControllersWithViews();

// After builder.Build() and middleware configuration:
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

If your template already adds .WithStaticAssets() to the route, keep it.

In Views/_ViewImports.cshtml, check that the Tag Helpers are enabled:

```cshtml
@using CourseDesk.Mvc
@using CourseDesk.Mvc.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

Run using **Ctrl + F5**. Open /Courses on the actual localhost URL shown by Visual Studio. Expected: the existing course list appears.

> All localhost URLs below are relative paths. Use your application's assigned HTTPS port.

---

# Iteration 7 — Model binding using query strings

## 2. What is query string model binding?

A query string supplies optional parameters after the question mark in a URL.

```text
/Courses/Index?search=SQL
│       │      │
│       │      └── Query parameter: search = SQL
│       └───────── Action: Index
└───────────────── Controller: CoursesController
```

**Model binding** is the framework mechanism that reads values from request sources such as route values, query strings and form fields, converts them to the expected types, and supplies them to action parameters or model properties.

| Request | Parameter source | Bound value |
|---|---|---|
| /Courses/Details/101 | Route | id = 101 (int) |
| /Courses/Index?search=SQL | Query string | search = "SQL" (string) |
| /Courses/Index | No search parameter | search = null |

### Step 7.1 — Modify the Index action

Open **Controllers/CoursesController.cs**. Keep the existing Courses collection and Details action. Replace only the existing Index method:

```csharp
public IActionResult Index([FromQuery] string? search)
{
    ViewBag.PortalName = "CourseDesk Training Portal";
    ViewData["Department"] = "Corporate Learning";
    ViewBag.Search = search;

    var result = Courses.AsEnumerable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        result = result.Where(c =>
            c.Name.Contains(
                search,
                StringComparison.OrdinalIgnoreCase));
    }

    return View(result.ToList());
}
```

Ensure these namespaces are available at the top of the controller (System and System.Linq are normally provided through implicit usings):

```csharp
using Microsoft.AspNetCore.Mvc;
using CourseDesk.Mvc.Models;
```

### Understand the code line by line

| Code | Explanation |
|---|---|
| IActionResult | Common interface for action results; View() returns a ViewResult |
| [FromQuery] | Explicitly binds the parameter from the URL query string |
| string? search | Search text may be absent or null |
| ViewBag.Search | Retains the current search value for redisplay in the input |
| AsEnumerable() | Starts with all courses as an enumerable sequence |
| IsNullOrWhiteSpace(search) | Detects null, empty and whitespace-only inputs |
| Where(c => ...) | LINQ predicate filters the courses |
| Contains(search, StringComparison.OrdinalIgnoreCase) | Matches the search text anywhere in the name, ignoring case |
| ToList() | Evaluates the filtered sequence and creates a list |
| View(result.ToList()) | Passes the list to the strongly typed view |

**Previous behavior:** Index always returned the complete list.

**New behavior:** Index returns either the complete list or matching courses, depending on search.

### Step 7.2 — Add the search form

Open **Views/Courses/Index.cshtml**. Ensure the model directive is compatible with the list passed by the controller. For the examples below use:

```cshtml
@model List<CourseDesk.Mvc.Models.Course>
```

Add the form **before** the existing course table:

```cshtml
<form asp-controller="Courses"
      asp-action="Index"
      method="get"
      class="mb-3">

    <input type="text"
           name="search"
           value="@ViewBag.Search"
           placeholder="Enter course name"
           class="form-control mb-2" />

    <button type="submit" class="btn btn-primary">
        Search
    </button>

    <a asp-action="Index"
       asp-controller="Courses"
       class="btn btn-secondary">
        Clear
    </a>
</form>

<p>@Model.Count matching course(s)</p>

@if (Model.Count == 0)
{
    <p class="alert alert-warning">
        No matching courses found.
    </p>
}
```

Keep the existing table and its foreach loop below the form. If the existing view declares IEnumerable<Course> instead of List<Course>, use Model.Count() rather than Model.Count.

| Markup | Purpose |
|---|---|
| asp-controller | Specifies the target MVC controller |
| asp-action | Specifies the target action |
| method="get" | Sends submitted values in the URL query string |
| name="search" | Matches the controller's search parameter name |
| value="@ViewBag.Search" | Redisplays the submitted search value |
| Clear link | Navigates to the Index action without search |

### Step 7.3 — Run and test

Save all files with Ctrl + Shift + S. Run the application using Ctrl + F5. Open /Courses/Index, type SQL and click Search.

Expected URL: /Courses/Index?search=SQL (the generated route may use the shorter /Courses?search=SQL).

Expected display:

```text
Search: SQL
1 matching course(s)

SQL Server | Database | 3 days | ₹3,000
```

| Test URL | Expected results |
|---|---|
| /Courses/Index | 3 courses |
| /Courses/Index?search=SQL | SQL Server |
| /Courses/Index?search=sql | SQL Server |
| /Courses/Index?search=Azure | Azure DevOps |
| /Courses/Index?search=Python | No matching courses |
| /Courses/Index?search= | All courses |

Click **Clear** to return to the full list.

### How the feature works

```text
Browser: GET /Courses/Index?search=SQL
                     |
                     v
Routing -> CoursesController.Index
                     |
                     v
Model binding: search = "SQL"
                     |
                     v
LINQ Where(...) filters Courses
                     |
                     v
View(filteredList) -> Index.cshtml
                     |
                     v
Browser displays SQL Server
```

**Learning outcome:** You can bind query string parameters, filter in-memory data and display the result using a strongly typed view.

---

# Iteration 8 — Enrollment form, HTTP GET and POST

## 3. Understand HTTP methods

| Aspect | GET | POST |
|---|---|---|
| Purpose | Retrieve/display information | Submit data for processing |
| CourseDesk example | Display enrollment form | Submit enrollment request |
| Input location in this example | Route or query string | Form-encoded request body |
| Expected server-side behavior | No state-changing operation | May create/update data |
| Example | GET /Courses/Enroll/101 | POST /Courses/Enroll |

POST does not encrypt data by itself; use HTTPS. In this lab the initial POST only displays the bound input and does not save an enrollment.

### Step 8.1 — Create the enrollment input model

In Solution Explorer:

1. Right-click **Models**.
2. Select **Add → Class**.
3. Enter **EnrollmentInput.cs**.
4. Click Add.
5. Replace the new file with:

**File: Models/EnrollmentInput.cs**

```csharp
namespace CourseDesk.Mvc.Models;

public class EnrollmentInput
{
    public int CourseId { get; set; }

    public string ParticipantName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int Seats { get; set; }
}
```

| Property | Type | Purpose |
|---|---|---|
| CourseId | int | Identifies the selected course |
| ParticipantName | string | Participant's name |
| Email | string | Participant's email address |
| Seats | int | Requested number of seats |

**Why a separate input model?** Course represents the course catalog. EnrollmentInput contains only the fields required for enrollment, avoiding binding unrelated course properties such as the fee or duration.

### Step 8.2 — Create the GET action

Open Controllers/CoursesController.cs and add this action inside the existing controller class:

```csharp
[HttpGet]
public IActionResult Enroll(int id)
{
    var course = Courses.FirstOrDefault(c => c.Id == id);

    if (course == null)
    {
        return NotFound();
    }

    var enrollment = new EnrollmentInput
    {
        CourseId = course.Id,
        Seats = 1
    };

    ViewBag.CourseName = course.Name;

    return View(enrollment);
}
```

| Code | What it does |
|---|---|
| [HttpGet] | Selects this action for GET requests |
| int id | Receives the course ID from the conventional route |
| FirstOrDefault() | Returns the selected course, or null if not found |
| NotFound() | Returns HTTP 404 if there is no such course |
| new EnrollmentInput | Creates the initial form model |
| Seats = 1 | Supplies the initial number of seats |
| ViewBag.CourseName | Sends the selected course name to the view |
| View(enrollment) | Renders Enroll.cshtml with the model |

### Step 8.3 — Create the enrollment view

1. Right-click **Views/Courses**.
2. Choose **Add → New Item**.
3. Select **Razor View - Empty** (or an equivalent MVC Razor View).
4. Name it **Enroll.cshtml**.
5. Paste the complete contents below.

**File: Views/Courses/Enroll.cshtml**

```cshtml
@model CourseDesk.Mvc.Models.EnrollmentInput

@{
    ViewData["Title"] = "Course Enrollment";
}

<h1>Course Enrollment</h1>
<h4>Course: @ViewBag.CourseName</h4>

<form asp-controller="Courses"
      asp-action="Enroll"
      method="post">

    <input asp-for="CourseId" type="hidden" />

    <div class="mb-3">
        <label asp-for="ParticipantName" class="form-label"></label>
        <input asp-for="ParticipantName" class="form-control" />
        <span asp-validation-for="ParticipantName"
              class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Email" class="form-label"></label>
        <input asp-for="Email" class="form-control" />
        <span asp-validation-for="Email"
              class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Seats" class="form-label"></label>
        <input asp-for="Seats" class="form-control" />
        <span asp-validation-for="Seats"
              class="text-danger"></span>
    </div>

    <div asp-validation-summary="ModelOnly"
         class="text-danger"></div>

    <button type="submit" class="btn btn-success">
        Submit Enrollment
    </button>

    <a asp-controller="Courses"
       asp-action="Index"
       class="btn btn-secondary">
        Cancel
    </a>
</form>
```

### What is a Tag Helper?

A Tag Helper processes Razor markup on the server and generates standard HTML. For example:

```cshtml
<input asp-for="ParticipantName" />
```

Results in HTML similar to:

```html
<input type="text" id="ParticipantName"
       name="ParticipantName" value="" />
```

| Tag Helper / attribute | Purpose |
|---|---|
| asp-for | Associates a control with a model property |
| asp-validation-for | Displays validation errors for that property |
| asp-validation-summary="ModelOnly" | Displays model-level errors |
| asp-controller / asp-action | Generate a URL for the form or link |
| type="hidden" | Submits the course ID without displaying a textbox |

A hidden field is not secure storage: a browser user can modify it. The server must verify the submitted course ID in Iteration 9.

### Step 8.4 — Add an Enroll Now button

Open **Views/Courses/Details.cshtml**. Add this link before the existing Back to Courses link:

```cshtml
<a asp-controller="Courses"
   asp-action="Enroll"
   asp-route-id="@Model.Id"
   class="btn btn-success mt-3">
    Enroll Now
</a>
```

The Anchor Tag Helper generates a URL such as /Courses/Enroll/101 using the ID from the selected course model.

Now run /Courses/Details/101 and click **Enroll Now**.

Expected: Course Enrollment, ASP.NET Core MVC, empty name and email, and Seats defaulting to 1.

### Step 8.5 — Create the POST action

In CoursesController.cs, add this second Enroll method. Keep the GET method.

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Enroll(EnrollmentInput enrollment)
{
    return Content(
        $"Course ID: {enrollment.CourseId}, " +
        $"Participant: {enrollment.ParticipantName}, " +
        $"Email: {enrollment.Email}, " +
        $"Seats: {enrollment.Seats}");
}
```

This is a temporary teaching implementation. Do not use it as a production enrollment endpoint. It demonstrates form binding without persistence or business validation.

Why can both actions be called Enroll? They have different parameter signatures, and MVC uses [HttpGet] and [HttpPost] to select the appropriate action based on the HTTP method.

**Anti-forgery protection:** The Form Tag Helper in this POST form generates an anti-forgery token, and [ValidateAntiForgeryToken] verifies it when the form is submitted. It helps mitigate cross-site request forgery (CSRF).

### Step 8.6 — Test form model binding

Run the project, select the course ID 101, and click Enroll Now. Enter:

| Field | Sample value |
|---|---|
| Participant Name | Arun Kumar |
| Email | arun@example.com |
| Seats | 2 |

Click **Submit Enrollment**.

Expected plain-text response:

```text
Course ID: 101, Participant: Arun Kumar, Email: arun@example.com, Seats: 2
```

### Step 8.7 — Observe the HTTP request and bound object

1. In the browser, press F12 and select Network.
2. Return to the form and submit it again.
3. Select the Enroll POST request.
4. Open Payload (or Form Data).
5. Inspect the submitted fields; an anti-forgery token will also be present.

```text
CourseId=101
ParticipantName=Arun Kumar
Email=arun@example.com
Seats=2
```

Model binding produces an EnrollmentInput object automatically:

```text
HTML form                  EnrollmentInput object
-------------------------------------------------
CourseId      "101"    ->  CourseId        101
ParticipantName "Arun Kumar" -> ParticipantName "Arun Kumar"
Email "arun@example.com" -> Email "arun@example.com"
Seats         "2"      ->  Seats           2 (int)
```

### Step 8.8 — Debug the concept

1. Stop the application.
2. Set a breakpoint on return Content(...) in the POST action.
3. Start debugging with F5.
4. Submit the form again.
5. Hover over enrollment or open **Debug → Windows → Locals**.
6. Expand enrollment to inspect each property.
7. Press F5 to continue.

**Learning outcome:** The browser submits form values, the MVC model binder constructs a typed object, and the action uses that object without manually reading individual form fields.

---

# Iteration 9 — Model validation and ModelState

## 4. Why is model binding alone insufficient?

Binding receives and converts input. Validation checks whether the input satisfies defined requirements. A value of 100 for Seats can bind correctly to int, yet violate the allowed range.

| Input | Problem |
|---|---|
| Empty name | Required information missing |
| Name longer than 100 characters | Exceeds permitted length |
| abcd | Invalid email format |
| Seats = 0 or 100 | Outside allowed range (1–5) |
| Seats = abc | Cannot convert to int |
| CourseId = 999 | Course does not exist |

### Step 9.1 — Add Data Annotations

Open **Models/EnrollmentInput.cs** and replace the entire file:

```csharp
using System.ComponentModel.DataAnnotations;

namespace CourseDesk.Mvc.Models;

public class EnrollmentInput
{
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Participant name is required")]
    [StringLength(100)]
    [Display(Name = "Participant Name")]
    public string ParticipantName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Seats must be between 1 and 5")]
    [Display(Name = "Number of Seats")]
    public int Seats { get; set; }
}
```

| Attribute | Purpose | Example |
|---|---|---|
| [Required] | Requires a value | Empty participant name fails |
| [StringLength(100)] | Restricts maximum string length | A 101-character name fails |
| [EmailAddress] | Checks email format (not mailbox existence) | abcd fails |
| [Range(1, 5)] | Restricts numeric value | 0 or 6 fails |
| [Display] | Provides metadata, such as a friendly label | Seats displays Number of Seats |

### Step 9.2 — Update the POST action

Open **Controllers/CoursesController.cs**. Replace only the POST Enroll action from Iteration 8. Keep the GET action, search action and Details action unchanged.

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

    return Content(
        $"Valid enrollment received for " +
        $"{enrollment.ParticipantName}");
}
```

### Why is each step important?

| Code | Purpose |
|---|---|
| FirstOrDefault(c => c.Id == enrollment.CourseId) | Verifies that the submitted course ID exists on the server |
| NotFound() | Rejects a nonexistent course |
| ViewBag.CourseName = course.Name | Restores the course name for the form on a failed POST |
| ModelState.IsValid | Checks that no binding or validation errors exist |
| return View(enrollment) | Redisplays the form with attempted values and errors |
| return Content(...) | Shows an illustrative success response |

In a normal MVC controller, binding and validation populate ModelState before the action runs; the action must explicitly check ModelState.IsValid. A valid ModelState alone does not prove that a course exists or that every business rule is satisfied.

### What is ModelState?

ModelState records submitted/attempted values and errors from both model binding and validation. For example, a nonnumeric Seats value causes a binding error, while Seats = 6 causes a range validation error.

```text
POST form submission
        |
        v
Model binding -> EnrollmentInput
        |
        v
Data Annotation validation -> ModelState
        |
        v
Controller checks course existence
        |
        +-- Course not found -> HTTP 404
        |
        v
ModelState.IsValid?
        |                    |
       false                true
        |                    |
        v                    v
Return View(enrollment)    Return success response
Show field errors          (No record saved in this lab)
```

### Step 9.3 — Enable client-side validation

Open **Views/Courses/Enroll.cshtml**. Add the following section **after** the closing form tag:

```cshtml
@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

Check **Views/Shared/_ValidationScriptsPartial.cshtml**. The file should load the validation libraries, for example:

```cshtml
<script src="~/lib/jquery-validation/dist/jquery.validate.min.js"></script>
<script src="~/lib/jquery-validation-unobtrusive/jquery.validate.unobtrusive.min.js"></script>
```

These paths assume the default template's local libraries; verify the actual files under wwwroot/lib if they differ.

In **Views/Shared/_Layout.cshtml**, confirm that jQuery is loaded before the optional Scripts section:

```cshtml
<script src="~/lib/jquery/dist/jquery.min.js"></script>
@await RenderSectionAsync("Scripts", required: false)
```

Keep the existing Bootstrap and site script tags in the layout. The RenderSectionAsync line is correct and does not require modification.

### Understand client-side versus server-side validation

| Client-side | Server-side |
|---|---|
| Runs in the browser | Runs on the server |
| Detects invalid inputs without a normal form submission | Validates submitted values before processing |
| Improves response speed and user experience | Enforces the rules even when browser scripts are unavailable |
| Can be bypassed | Must always be performed |

### Step 9.4 — Test invalid and valid data

Save the project, stop debugging if necessary and restart with Ctrl + F5. Visit /Courses/Enroll/101.

| Test | Name | Email | Seats | Expected behavior |
|---|---|---|---:|---|
| TC01 | Empty | arun@example.com | 2 | Participant name is required |
| TC02 | Arun Kumar | Empty | 2 | Email is required |
| TC03 | Arun Kumar | abcd | 2 | Enter a valid email address |
| TC04 | Arun Kumar | arun@example.com | 0 | Seats must be between 1 and 5 |
| TC05 | Arun Kumar | arun@example.com | 6 | Seats must be between 1 and 5 |
| TC06 | Arun Kumar | arun@example.com | 1 | Valid enrollment received |
| TC07 | Arun Kumar | arun@example.com | 5 | Valid enrollment received |

Browser-native validation or jQuery validation may prevent submission and show messages slightly differently. To verify the server path, use the next step.

Expected successful response:

```text
Valid enrollment received for Arun Kumar
```

### Step 9.5 — Verify server-side validation

1. Set a breakpoint on if (!ModelState.IsValid) in the POST action.
2. Start debugging with F5 and open the enrollment form.
3. For this local test only, temporarily disable JavaScript in browser developer tools and reload.
4. If native browser validation still blocks an invalid submission, temporarily add the HTML novalidate attribute to the form using the browser's Elements inspector. Do not change the production view.
5. Submit a valid course ID with Seats = 0, or submit an empty participant name.
6. In Visual Studio, inspect ModelState.IsValid and ModelState["Seats"] or ModelState["ParticipantName"] in the Watch window.
7. Continue execution. The server should return the enrollment form with validation messages.
8. Restore normal browser settings afterward.

This test is intended for the local training application. The server retains the anti-forgery requirement.

### Step 9.6 — Verify an invalid course ID

Navigate to /Courses/Enroll/999. The GET action should return HTTP 404.

In the local training application, you can also use the browser Elements inspector to change the hidden CourseId value to 999 for a valid form, then submit. The POST action should reject it with HTTP 404 rather than process an enrollment.

---

## 5. Troubleshooting common errors

| Symptom | Likely cause | Solution |
|---|---|---|
| Partial view '_ValidationScriptPartial' not found | Missing s in Scripts | Use _ValidationScriptsPartial |
| Error highlighted on RenderSectionAsync in _Layout.cshtml | A view's Scripts section references a missing partial | Fix the partial name in Enroll.cshtml, not the layout |
| Validation partial not present | File was removed or renamed | Restore Views/Shared/_ValidationScriptsPartial.cshtml and verify the script paths |
| asp-for appears literally in HTML | Tag Helpers not imported | Verify @addTagHelper in Views/_ViewImports.cshtml |
| Model binding leaves values empty | Form field names do not match model properties | Use asp-for or matching name attributes |
| Model.Count fails to compile | View uses IEnumerable<Course> | Use Model.Count() or declare List<Course> |
| POST returns HTTP 400 | Anti-forgery token or cookie absent/invalid | Use the MVC Form Tag Helper and reload the form; keep anti-forgery validation enabled |
| Server validation works but live validation does not | Missing validation scripts or incorrect load order | Verify jQuery, validation libraries and Scripts section in the browser Network tab |
| Enroll Now returns 404 | Invalid course ID or missing action/route | Verify asp-route-id and the GET Enroll action |
| No search matches unexpectedly | Different property names or seed data | Verify Courses and c.Name, and the search input name |

### Important correction from the previous error

The correct file and reference use **Scripts (plural)**:

```cshtml
<partial name="_ValidationScriptsPartial" />
```

The incorrect spelling is _ValidationScriptPartial (singular). Do not remove RenderSectionAsync or disable server-side validation to hide the exception.

## 6. Revision: what was covered?

| Concept | Implementation |
|---|---|
| Query string model binding | [FromQuery] string? search |
| LINQ filtering | Where and Contains |
| HTTP GET | Display initial enrollment form |
| HTTP POST | Receive submitted enrollment |
| Input model | EnrollmentInput |
| MVC Tag Helpers | Form, Input, Label, Anchor and Validation |
| Anti-forgery | [ValidateAntiForgeryToken] with form token |
| Data Annotations | Required, StringLength, EmailAddress, Range, Display |
| ModelState | Binding and validation errors, IsValid |
| Client-side validation | _ValidationScriptsPartial |
| Server-side validation | Check course existence and ModelState before acceptance |

## 7. Practice exercises

1. Search by course category as well as course name.
2. Add a mobile-number field to EnrollmentInput and apply suitable validation.
3. Test Seats at the boundary values 1, 5, 0 and 6.
4. Use the debugger to compare a successful submission and an invalid submission.
5. Explain why an existing course ID must be validated even though it is submitted through a hidden input.

The next iteration can introduce TempData and the Post/Redirect/Get pattern for a confirmation message. This guide intentionally stops at Iteration 9, as in the supplied notes.

> The code is designed as a continuation of the existing CourseDesk.Mvc project and has not been run against your local Visual Studio solution. Expected outputs are illustrative and assume the three sample course records.

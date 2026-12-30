# ASP.NET Core MVC (.NET 10) — Hands-on Assignment

## ToolLend — Equipment Rental Portal

An engineering company wants a web application that allows employees to view available equipment and submit rental requests.

Create an ASP.NET Core MVC application named **ToolLend.Mvc** using the following sample data.

| Equipment ID | Equipment Name | Category | Brand | Daily Rental Cost (₹) |
|---:|---|---|---|---:|
| 201 | Digital Multimeter | Testing | Fluke | 150 |
| 202 | Cordless Drill | Power Tools | Bosch | 250 |
| 203 | Laser Distance Meter | Measuring | Leica | 200 |
| 204 | Thermal Imaging Camera | Testing | FLIR | 750 |
| 205 | Portable Projector | Presentation | Epson | 500 |

Create a model, controller action and Razor view to display the above equipment data in a table. Display the application name using ViewBag and the department name using ViewData.

Provide a search option to search equipment by name and a **View Details** link to display the selected equipment information.

Create a **Rent Equipment** form with the following fields:

| Field | Validation |
|---|---|
| Equipment ID | Selected equipment |
| Employee Name | Required, maximum 100 characters |
| Email | Required, valid email format |
| Rental Days | Between 1 and 7 |

Use GET and POST action methods to display and submit the form. Validate the submitted information and show appropriate error messages for invalid input. On successful submission, display a confirmation message with the equipment name, employee name, number of rental days and total rental cost (daily rental cost × rental days).

Use in-memory sample data; a database is not required.

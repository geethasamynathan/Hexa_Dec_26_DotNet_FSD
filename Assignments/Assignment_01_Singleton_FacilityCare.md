# Assignment 01 — Singleton Design Pattern
## FacilityCare: Centralized Facility Configuration Management

**Technology:** C#, .NET 10 Console Application, Visual Studio 2026 or VS Code  
**Category:** Creational design pattern  
**Difficulty:** Intermediate  
**Suggested duration:** 60–75 minutes  
**Maximum marks:** 100

## 1. Business scenario

FacilityCare manages office buildings. Its maintenance, visitor management and security modules use common operational settings, including the facility name, maximum visitor capacity and maintenance mode.

All modules running within the same console application must see the same configuration. For example, when an administrator enables maintenance mode, visitor management and security must immediately use that updated setting.

## 2. Existing approach and difficulties

In the existing application, each module creates its own configuration object.

- Changes made by the administrator affect only one configuration object.
- Security and visitor management may display different maintenance statuses.
- Multiple objects hold duplicate settings.
- Concurrent requests may unintentionally create multiple configuration instances.

Management wants one shared configuration instance per application process.

## 3. What you must achieve

Develop a console application using the **Singleton design pattern** to ensure that the facility configuration service has only one instance within the running process and that all modules access the same instance.

Do not implement a database, web application or network service. Use in-memory data.

## 4. Initial configuration

| Setting | Initial value |
|---|---|
| Facility name | Harmony Business Park |
| Maximum visitor capacity | 150 |
| Maintenance mode | Disabled |
| Security desk extension | 101 |

## 5. Functional requirements

### Task 1 — Configuration management

- Maintain the four configuration settings.
- Display the current configuration.
- Allow the administrator to change visitor capacity and maintenance mode.
- Reject visitor capacity below 1 or above 500.
- Ensure invalid changes do not modify existing values.

### Task 2 — Module integration

Create three independent application modules:

- Visitor Management: display capacity and whether new visitor registrations are allowed.
- Maintenance: display current maintenance status and allow authorized administrative changes through the demo menu.
- Security: display facility name, security extension and maintenance status.

During maintenance mode, new visitor registration must be reported as unavailable. When maintenance mode is disabled, registration must be reported as available.

Each module must obtain the same shared configuration instance. Do not pass around separately created configuration copies.

### Task 3 — Implement Singleton

- Prevent external callers from directly creating additional configuration instances.
- Provide controlled access to the single shared instance.
- Ensure concurrent requests cannot create additional instances.
- Demonstrate object identity across the modules, not merely matching property values.
- Explain why this pattern belongs to the creational category in your own words.

### Task 4 — Console menu

Provide menu options to:

1. Display facility configuration.
2. Change maximum visitor capacity.
3. Enable or disable maintenance mode.
4. Display visitor management status.
5. Display security status.
6. Verify shared instance identity, including concurrent access.
7. Exit.

## 6. Acceptance tests

Run the following scenarios and capture actual results.

| ID | Action | Expected behavior |
|---|---|---|
| S01 | Start application and display configuration | All four initial settings are shown |
| S02 | Request configuration independently from two modules | Both references identify the same object |
| S03 | Change capacity to 200 through administration | Visitor module reports 200 |
| S04 | Enable maintenance mode | Visitor registration unavailable; security shows enabled |
| S05 | Disable maintenance mode | Visitor registration available; security shows disabled |
| S06 | Enter capacity 0 or 501 | Validation message; existing capacity remains unchanged |
| S07 | Request the instance from 20 concurrent tasks | All 20 references identify the same object |
| S08 | Enter an invalid menu option | Application remains running and displays a useful message |

For the concurrent access test, use a fresh process or arrange the test so that the first requests can occur concurrently. A test performed only after initialization does not establish safe initialization.

## 7. Technical constraints

- Target .NET 10 (net10.0).
- Use separate classes for the modules.
- Use meaningful names, encapsulation and input validation.
- A static-only utility class is not sufficient as a demonstration of Singleton object identity.
- Do not use an external Singleton library.
- Do not claim that a process-local Singleton is shared across multiple processes.
- Keep concurrent testing focused on instance creation; menu updates may run sequentially.

## 8. Deliverables

Submit one ZIP containing:

- Runnable .NET 10 project with source files.
- README describing execution steps and design decisions.
- A class or object relationship diagram showing the shared instance.
- Evidence of all eight acceptance tests.
- A short explanation of the original problem and how Singleton resolves it.
- A note about limitations if the application is deployed to multiple processes.

## 9. Evaluation rubric

| Criteria | Marks |
|---|---:|
| Correct Singleton implementation and instance identity | 30 |
| Concurrent initialization verification | 15 |
| Integration across three modules | 20 |
| Configuration updates and validation | 15 |
| Console usability and error handling | 10 |
| Documentation, diagram and test evidence | 10 |
| **Total** | **100** |

## 10. Review questions

1. Why is duplicating the configuration object problematic?
2. How did you ensure only one instance can be created?
3. How did you verify identity rather than equality of values?
4. What changes would be needed if FacilityCare ran on multiple servers?

> This is a requirements-only assignment. Participants must determine the design and implement the application independently.

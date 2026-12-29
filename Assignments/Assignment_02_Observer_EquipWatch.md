# Assignment 02 — Observer Design Pattern
## EquipWatch: Industrial Equipment Status Monitoring

**Technology:** C#, .NET 10 Console Application, Visual Studio 2026 or VS Code  
**Category:** Behavioral design pattern  
**Difficulty:** Intermediate  
**Suggested duration:** 60–90 minutes  
**Maximum marks:** 100

## 1. Business scenario

EquipWatch monitors industrial equipment in a manufacturing facility. When a machine changes its operating status, the maintenance team, production dashboard and audit department must receive relevant updates.

Different teams may subscribe or unsubscribe from equipment notifications while the application is running.

## 2. Existing approach and difficulties

The existing monitoring module directly calls the maintenance, production and audit modules whenever a machine status changes.

- Every new notification consumer requires changes to the monitoring module.
- The monitoring logic depends on specific consumer classes.
- Notifications cannot easily be enabled or disabled at runtime.
- A consumer failure may prevent other teams from receiving updates.

The business requires a loosely coupled, subscription-based notification mechanism.

## 3. What you must achieve

Implement the **Observer design pattern** to allow an equipment status publisher to notify registered observers whenever its status changes, without directly depending on concrete observer types.

The application must demonstrate registration, notification, unregistration and independent observer behavior.

## 4. Sample equipment

| Equipment ID | Equipment name | Initial status |
|---|---|---|
| EQ101 | Hydraulic Press | Running |
| EQ102 | Packaging Conveyor | Running |

Supported statuses: Running, Warning, Stopped, Under Maintenance.

A notification must include the equipment ID, name, previous status, new status and event timestamp.

## 5. Functional requirements

### Task 1 — Equipment monitoring

- Maintain both sample equipment records.
- Provide a way to change the status of a selected machine.
- Reject unknown equipment IDs and invalid status values.
- Do not publish a notification when the status is unchanged.
- Display current equipment statuses.

### Task 2 — Independent observer modules

Implement the following three observers.

| Observer | Required behavior |
|---|---|
| Maintenance Team | Report an alert only for Warning or Stopped |
| Production Dashboard | Display every actual status change |
| Audit Department | Record every actual status change in an in-memory audit history |

An observer that receives an irrelevant event must not produce an inappropriate alert.

### Task 3 — Observer subscription lifecycle

- Register and unregister observers at runtime for each machine.
- Prevent duplicate registration for the same observer and machine.
- Notify only observers currently subscribed to that machine.
- Permit an observer to subscribe to both machines independently.
- Handle attempts to unregister an observer that is not registered.
- Add a fourth observer of your choice without modifying the publisher's notification logic.

### Task 4 — Notification reliability

- Demonstrate a test observer that intentionally fails during notification.
- Ensure remaining subscribed observers still receive the event.
- Report the failed observer clearly.
- Preserve the new machine status even if this demonstration observer fails.

### Task 5 — Console menu

Provide menu options to:

1. Display equipment statuses.
2. Subscribe an observer to equipment.
3. Unsubscribe an observer.
4. Change equipment status.
5. Display subscriptions.
6. Display audit history.
7. Demonstrate observer failure handling.
8. Exit.

## 6. Acceptance tests

Begin with all three standard observers subscribed to EQ101 and only the dashboard subscribed to EQ102. Perform scenarios in sequence unless otherwise stated.

| ID | Action | Expected behavior |
|---|---|---|
| O01 | Change EQ101 from Running to Warning | Maintenance alert, dashboard update and one audit record |
| O02 | Set EQ101 to Warning again | No new notification or audit entry |
| O03 | Unsubscribe maintenance from EQ101 | Subscription removed |
| O04 | Change EQ101 to Stopped | Dashboard and audit receive event; maintenance receives nothing |
| O05 | Change EQ102 to Warning | Only dashboard receives event |
| O06 | Subscribe dashboard to EQ102 twice | One registration remains; no duplicate notifications |
| O07 | Change unknown equipment EQ999 | Validation message; no notification |
| O08 | Subscribe failing observer and a working observer to EQ101; change to Running | Failure reported; working observer receives event |
| O09 | Attempt to unregister an absent observer | Application handles the request safely |
| O10 | Add and subscribe a new observer | It receives a subsequent event without changes to existing publisher logic |

## 7. Technical constraints

- Target .NET 10 (net10.0).
- Use an abstraction or event-based contract for notification.
- Keep publisher and observer responsibilities separate.
- Do not implement the publisher as a list of hard-coded calls to concrete departments.
- Use in-memory storage and simulated notifications; no email credentials, external services or actual factory systems are required.
- A notification is a synchronous console demonstration, not a guaranteed distributed messaging system.

## 8. Deliverables

Submit one ZIP containing:

- Runnable .NET 10 project with source files.
- README explaining how to run and exercise the application.
- Class or sequence diagram showing subscription and notification flow.
- Screenshots or console logs for all ten acceptance tests.
- A short explanation of the previous approach, coupling problems and how Observer addresses them.
- Evidence that the additional observer does not require changes to publisher notification logic.

## 9. Evaluation rubric

| Criteria | Marks |
|---|---:|
| Correct publisher–observer design | 25 |
| Registration, unregistration and duplicate prevention | 20 |
| Status change and observer-specific behavior | 20 |
| Multiple machines and independent subscriptions | 10 |
| Failure isolation and input validation | 10 |
| Extensibility with fourth observer | 5 |
| Documentation, diagram and test evidence | 10 |
| **Total** | **100** |

## 10. Review questions

1. What is the difference between the publisher and an observer?
2. Why should the publisher avoid direct dependence on concrete consumers?
3. How does your application prevent duplicate notifications?
4. What happens when one observer fails?
5. How would distributed notifications differ from this in-process design?

> This is a requirements-only assignment. Participants must determine the design and implement the application independently.

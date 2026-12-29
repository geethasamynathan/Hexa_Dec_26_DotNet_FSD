# Assignment 03 — Adapter Design Pattern
## TravelDesk: Corporate Travel Booking Integration

**Technology:** C#, .NET 10 Console Application, Visual Studio 2026 or VS Code  
**Category:** Structural design pattern  
**Difficulty:** Intermediate  
**Suggested duration:** 60–90 minutes  
**Maximum marks:** 100

## 1. Business scenario

TravelDesk is a corporate travel booking application. Employees book hotels through its existing reservation service.

The company has partnered with a legacy hotel provider whose booking operation, parameter formats and response structure are different from the application's established booking contract.

TravelDesk must support both providers without rewriting the existing booking workflow.

## 2. Existing approach and difficulties

The application originally supported only its internal hotel reservation provider. A proposed integration adds separate booking logic directly to the main workflow for the legacy provider.

- Business logic becomes dependent on provider-specific interfaces.
- The legacy provider uses dates and booking amounts in different formats.
- Application code needs to understand each provider's response structure.
- Every new provider introduces more conditional branches and duplicated conversion logic.
- The existing booking service is harder to maintain and test.

The business requires an integration layer that allows the incompatible provider to work through TravelDesk's existing booking contract.

## 3. What you must achieve

Develop a console application that uses the **Adapter design pattern** to integrate a simulated legacy hotel provider with the existing TravelDesk hotel booking workflow.

The legacy provider's public contract must remain unchanged after the initial simulation is created. Do not connect to a real booking provider.

## 4. Application booking contract

A TravelDesk booking request contains:

| Field | Example |
|---|---|
| Employee ID | EMP1001 |
| Hotel code | H101 |
| Check-in date | 2027-01-15 |
| Number of nights | 2 |
| Room type | Standard |
| Total amount in INR | 4500.50 |

The application expects a normalized booking response containing:

- Success or failure status.
- Reservation reference (when successful).
- Total amount in INR.
- Human-readable message.

The existing internal provider already supports this contract.

## 5. Legacy provider contract

Create a simulated legacy provider with the following fixed external contract. This is an interface specification, not implementation code.

| Legacy request field | Required format |
|---|---|
| Customer reference | Employee ID |
| Property reference | Hotel code |
| Arrival date | yyyyMMdd string |
| Departure date | yyyyMMdd string |
| Room class | STD for Standard; DLX for Deluxe |
| Charge | Integer paise (1 INR = 100 paise) |

Legacy response fields:

| Field | Meaning |
|---|---|
| Result code | 0 = success; 1 = unavailable; 2 = invalid request |
| Confirmation number | Legacy reservation reference on success |
| Charged amount | Integer paise; zero on failure |

Simulate the following supplier behavior:

- H101 and H102 are valid hotel codes.
- H102 is unavailable for all requests.
- Unsupported room classes or unknown hotel codes return result code 2.
- Successful reservations return a nonempty confirmation number and the requested charge in paise.
- Failed reservations return no confirmation and a zero charge.

Treat the provider implementation as external code once built. Do not alter its public contract to make it match TravelDesk.

## 6. Functional requirements

### Task 1 — Existing reservation workflow

- Create a common booking request and response representation.
- Support the internal reservation provider through the application's established booking contract.
- Validate employee ID, hotel code, check-in date format, nights (1–30), room type (Standard or Deluxe), and total amount (positive, at most 100,000 INR and at most two decimal places).
- Reject invalid input without calling a provider.
- The check-in date is a demo input; validate its calendar format, not whether it is in the future.

### Task 2 — Legacy provider integration

- Integrate the legacy provider using Adapter.
- Convert check-in and calculated check-out to legacy date format.
- Calculate check-out as check-in plus the number of nights.
- Translate the supported room types into legacy room classes.
- Convert INR amounts into integer paise exactly.
- Convert legacy results into the application's normalized response, including amount and success/failure message.

### Task 3 — Common workflow

- Allow users to choose either provider.
- Keep the booking workflow independent of the legacy provider's specific date, monetary and response formats.
- Run both providers through the same application booking contract.
- Provider choice may happen at the menu or composition layer; provider-specific conversions must not appear in the common workflow.
- Display a consistent booking result regardless of provider.

### Task 4 — Console operations

Provide menu options to:

1. Book a hotel using the internal provider.
2. Book a hotel using the legacy provider.
3. Display booking history.
4. Exit.

Store successful bookings in memory. Include the chosen provider, booking details and normalized response. Failed requests must not create successful history entries.

## 7. Acceptance tests

| ID | Action | Expected behavior |
|---|---|---|
| A01 | Internal provider: EMP1001, H101, 2027-01-15, 2 nights, Standard, INR 4500.50 | Successful normalized response and history entry |
| A02 | Legacy provider with same inputs | Successful normalized response; legacy date fields 20270115 and 20270117, room STD, amount 450050 paise |
| A03 | Legacy: H101, Deluxe, 1 night, INR 6000.25 | Room DLX; charge 600025 paise; normalized total INR 6000.25 |
| A04 | Legacy: H102, valid request | Unavailable message; unsuccessful response; no successful history entry |
| A05 | Legacy: unknown hotel H999 | Invalid-provider-request response; no successful history entry |
| A06 | Nights 0 or 31; invalid calendar date | Application validation error; provider not called |
| A07 | Invalid room type or amount with more than two decimal places | Application validation error; provider not called |
| A08 | Legacy: arrival 2027-01-31, 2 nights | Legacy departure 20270202 |
| A09 | Switch from internal provider to legacy provider | Same common workflow and consistent response fields |
| A10 | Display history after successful and failed operations | Only successful bookings are recorded |

For tests A02, A03 and A08, capture diagnostic evidence of the values received by your simulated provider without changing its public contract.

## 8. Technical constraints

- Target .NET 10 (net10.0).
- Use decimal monetary values in the application.
- Keep conversion responsibility within the integration layer.
- Do not change the legacy provider contract after creating the simulation.
- Do not duplicate the booking workflow for each provider.
- Use local simulated providers; no real API calls, payments, credentials or databases.
- Demonstrate why the pattern is structural rather than creational or behavioral.

## 9. Deliverables

Submit one ZIP containing:

- Runnable .NET 10 project and source files.
- README with execution steps and provider contract details.
- Class or sequence diagram showing the existing workflow and legacy integration.
- Console logs or screenshots for all ten acceptance tests.
- A short explanation of the original integration challenge and the role of Adapter.
- Evidence that provider conversion logic is not duplicated in the main workflow.

## 10. Evaluation rubric

| Criteria | Marks |
|---|---:|
| Correct Adapter implementation and compatibility | 30 |
| Date, room type and amount conversion | 20 |
| Response normalization and failure handling | 15 |
| Common workflow and provider independence | 15 |
| Input validation and booking history | 10 |
| Documentation, diagram and test evidence | 10 |
| **Total** | **100** |

## 11. Review questions

1. Why was direct integration with the legacy provider difficult?
2. How is its interface incompatible with the application's contract?
3. Where did you place conversion responsibilities and why?
4. How could another incompatible booking provider be integrated without rewriting the common workflow?

> This is a requirements-only assignment. Participants must determine the design and implement the application independently.

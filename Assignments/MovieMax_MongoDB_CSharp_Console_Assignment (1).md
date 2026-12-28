# MovieMax – Cinema Booking and Showtime Management System

## MongoDB with C# .NET – Hands-on Assignment

| Item | Details |
|---|---|
| Difficulty | Easy to Medium |
| Estimated duration | 90–120 minutes |
| Application type | C# .NET Console Application |
| Database | MongoDB |

## 1. Business scenario

MovieMax is a cinema management company that operates multiple cinema screens. The company requires a console-based application to maintain movie information, show timings, ticket prices and seat availability.

Develop a menu-driven C# console application that communicates with MongoDB to perform CRUD operations, search movie shows and manage ticket bookings.

### Application architecture

```text
+---------------------------------------+
| C# .NET Console Application           |
| Menu-driven interface                 |
+-------------------+-------------------+
                    |
                    v
+---------------------------------------+
| MongoDB.Driver                        |
| Insert, read, update and delete       |
+-------------------+-------------------+
                    |
                    v
+---------------------------------------+
| MongoDB Server                        |
| Database: moviemax_db                 |
| Collection: showtimes                 |
+---------------------------------------+
```

## 2. Software requirements

- Visual Studio 2026
- .NET SDK
- MongoDB Community Server
- MongoDB Compass or MongoDB Shell (mongosh)
- MongoDB.Driver NuGet package

## 3. Database requirements

Create the following database and collection using MongoDB Compass or MongoDB Shell before developing the console application.

| Property | Value |
|---|---|
| Database name | `moviemax_db` |
| Collection name | `showtimes` |
| Connection string | `mongodb://localhost:27017` |
| Console project name | `MovieMaxConsoleApp` |

## 4. Document structure

Each document represents a movie show scheduled in a cinema screen.

| Field | Data type | Description |
|---|---|---|
| `_id` | ObjectId | MongoDB document identifier |
| `showId` | String | Unique show identifier |
| `movieName` | String | Name of the movie |
| `genre` | String | Movie category |
| `language` | String | Movie language |
| `ticketPrice` | Number | Ticket price per person |
| `totalSeats` | Integer | Total seats in the screen |
| `availableSeats` | Integer | Seats available for booking |
| `showTime` | String | Scheduled show timing |
| `active` | Boolean | Whether the show is available |
| `theatre` | Embedded document | Cinema and screen details |
| `facilities` | Array | Available cinema facilities |

## 5. Initial sample documents

Create the MongoDB database and collection specified above. Populate the collection with the six documents represented by the following tables before starting the console application.

Each row represents one document. The two tables describe different fields of the **same six documents**, linked by showId; do not create separate collections from the tables.

### Table A – Movie and show details

| showId | movieName | genre | language | ticketPrice (₹) | totalSeats | availableSeats | showTime | active |
|---|---|---|---|---:|---:|---:|---|---|
| S101 | Mission Galaxy | Action | English | 250 | 100 | 65 | 10:00 AM | true |
| S102 | Village Festival | Comedy | Tamil | 180 | 120 | 40 | 01:30 PM | true |
| S103 | Beyond Earth | Science Fiction | English | 350 | 80 | 25 | 04:00 PM | true |
| S104 | The Hidden Journey | Thriller | Tamil | 200 | 100 | 0 | 06:30 PM | true |
| S105 | Family Reunion | Drama | Hindi | 150 | 100 | 75 | 09:00 AM | true |
| S106 | Ocean Adventure | Adventure | English | 300 | 80 | 50 | 09:00 PM | false |

### Table B – Theatre and facilities

| showId | theatre.name | theatre.screenNumber | facilities (array) |
|---|---|---:|---|
| S101 | MovieMax Central | 1 | Dolby Atmos, AC |
| S102 | MovieMax Central | 2 | AC, Recliner |
| S103 | MovieMax Elite | 1 | 3D, Dolby Atmos, AC |
| S104 | MovieMax Elite | 2 | AC |
| S105 | MovieMax Central | 3 | AC |
| S106 | MovieMax Elite | 3 | 3D, AC |

### Data preparation requirements

- Store theatre as one embedded document containing name and screenNumber.
- Store facilities as an array of individual strings.
- Store ticketPrice and seat quantities as numbers, screenNumber as an integer and active as a Boolean.
- Allow MongoDB to generate the _id field.
- Verify that exactly six initial documents exist and each showId is unique.
- Participants must prepare the documents and determine how to populate the collection independently.

## 6. Application development guidelines

Develop a simple C# .NET console application using ordinary classes and Program.cs. Use the local MongoDB instance for all data operations. Changes made in the console application must be reflected in MongoDB.

No service layer, repository pattern, dependency injection or separate architectural layers are required. Participants may decide how to organize their classes and application logic.

## 7. Console application requirements

Create a menu-driven console application with the following options:

```text
===========================================
 MOVIEMAX - CINEMA MANAGEMENT SYSTEM
===========================================
 1. Add a new movie show
 2. Display all movie shows
 3. Search show by Show ID
 4. Search movies by genre
 5. Search movies by language
 6. Search movies by ticket price range
 7. Display available movie shows
 8. Update ticket price
 9. Book movie tickets
10. Cancel booked tickets
11. Delete a movie show
12. Sort movies by ticket price
13. Display unique movie genres
 0. Exit
===========================================
Enter your choice:
```

The application should continue displaying the menu until the user selects Exit.

## 8. Functional requirements

### Task 1 – Add a new movie show

Accept movie and theatre details from the user and insert a new document into MongoDB.

**Validation:**

- Show ID must be unique.
- Ticket price must be greater than zero.
- Total seats must be positive.
- Available seats must be between zero and total seats.
- Movie name must not be empty.

### Task 2 – Display all movie shows

Retrieve all documents from the collection and display them in a readable tabular format.

### Task 3 – Search by Show ID

Accept a Show ID from the user and display the corresponding document. Display an appropriate message if the show does not exist.

### Task 4 – Filter movies by genre

Accept a genre such as Action, Comedy or Thriller and retrieve matching movie shows.

### Task 5 – Filter movies by language

Display movies available in the language entered by the user.

### Task 6 – Filter by ticket price range

Accept minimum and maximum ticket prices. The range must be inclusive, and the minimum must not exceed the maximum.

Sample input:

- Minimum price: ₹150
- Maximum price: ₹250

Expected matching shows: S101, S102, S104 and S105 using the initial dataset.

### Task 7 – Display available movie shows

Retrieve only shows satisfying both conditions:

- Show is active.
- Available seats are greater than zero.

Expected result for the initial dataset: S101, S102, S103 and S105.

### Task 8 – Update ticket price

Accept the Show ID and new ticket price. Update only the ticket price without replacing the complete document. Reject invalid prices and report when the show is not found.

### Task 9 – Book movie tickets

Accept the Show ID and number of tickets required.

**Business rules:**

- The show must exist and be active.
- Requested ticket quantity must be positive.
- Sufficient seats must be available.
- Calculate the total ticket amount.
- Reduce the available seat count by the requested quantity. The available seat count must never become negative.

**Sample execution:**

```text
Enter Show ID: S101
Enter number of tickets: 3

Movie: Mission Galaxy
Ticket price: Rs. 250
Available seats before booking: 65
Number of tickets booked: 3
Total booking amount: Rs. 750
Remaining seats: 62

Booking successful.
```

### Task 10 – Cancel booked tickets

Accept the Show ID and cancellation quantity.

Increase the available seat count without exceeding total seating capacity. Reject non-positive quantities and requests for nonexistent shows.

For this simplified assignment, cancellations represent seat-count adjustments; individual customer booking records are outside the scope.

Example: After booking three tickets for S101, cancel two tickets. The available seat count increases from 62 to 64.

### Task 11 – Delete a movie show

Accept the Show ID and request user confirmation before deleting the corresponding document.

### Task 12 – Sort movies by ticket price

Provide options to display movies in:

- Ascending order.
- Descending order.

### Task 13 – Display unique genres

Retrieve and display distinct movie genres without duplicates.

## 9. Suggested project structure

```text
MovieMaxConsoleApp/
|
+-- MovieShow.cs
+-- Theatre.cs
+-- Program.cs
+-- MovieMaxConsoleApp.csproj
```

| File | Purpose |
|---|---|
| MovieShow.cs | Represent movie show information. |
| Theatre.cs | Represent the embedded theatre information. |
| Program.cs | Entry point, console menu, user input and application logic. |

Participants may create additional ordinary classes if needed. They are responsible for selecting the database operations, designing their code and implementing the required functionality independently.

## 10. Test scenarios

Execute the tests using the initial sample data unless the expected result depends on a prior test, as specified below.

| Test ID | Scenario | Expected result |
|---|---|---|
| TC01 | Add a valid movie show with a new ID | Document inserted |
| TC02 | Add duplicate Show ID | Insertion rejected |
| TC03 | Search S101 | Mission Galaxy details displayed |
| TC04 | Search nonexistent Show ID | Show not found |
| TC05 | Filter Tamil movies | Matching shows displayed |
| TC06 | Search price range ₹150–₹250 | Matching shows displayed |
| TC07 | Book 3 tickets for S101 | Available seats decrease from 65 to 62 |
| TC08 | Book tickets for S104 | Booking rejected: no seats |
| TC09 | Book tickets for inactive S106 | Booking rejected |
| TC10 | Cancel 2 tickets after TC07 | Available seats increase to 64 |
| TC11 | Update ticket price | Updated price stored |
| TC12 | Delete a test show after confirmation | Document removed |

## 11. Evaluation rubric

| Evaluation criteria | Marks |
|---|---:|
| MongoDB database and sample data creation | 10 |
| C# application connectivity | 15 |
| CRUD operations | 25 |
| Search and filtering | 20 |
| Booking and cancellation functionality | 20 |
| Validation, exception handling and code quality | 10 |
| **Total** | **100** |

## 12. Submission requirements

Participants must submit:

- Complete C# .NET console application source code.
- Evidence of the MongoDB database, collection and six initial documents.
- Screenshots demonstrating the executed functionalities.
- Test execution results.
- README containing application setup and execution instructions.

---

**Assignment scope:** This is a requirements-based assignment. No implementation code, MongoDB insertion queries or prescribed database methods are supplied. Participants are expected to prepare the data, develop the application and test it independently.

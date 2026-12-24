# SmartCart MongoDB Tutorial

## Module 1 – NoSQL concepts and MongoDB basics

### 1.1 What is NoSQL?

NoSQL (Not Only SQL) refers to a family of databases that provide data models other than the traditional relational table model.

NoSQL does not mean that relational databases are obsolete. Both SQL and NoSQL databases solve different kinds of problems.

#### Relational database

Data is organised into tables, rows and columns.

Examples: SQL Server, PostgreSQL, MySQL, Oracle.

#### Document database

Data is organised into documents that can contain nested objects and arrays.

Example: MongoDB.

#### Key-value database

Data is accessed primarily through a unique key.

Example: Redis.

#### Graph database

Represents entities and relationships as nodes and edges.

Example: Neo4j.

#### Wide-column database

Organises large distributed datasets around partition keys and column families.

Example: Cassandra.

### 1.2 RDBMS vs MongoDB

Consider the SmartCart product catalogue.

#### Relational approach

Multiple related tables accessed using joins.
SQL query:

```sql
SELECT 
    p.ProductName,
    p.Price,
    c.CategoryName,
    s.AttributeName,
    s.AttributeValue
FROM Products p
JOIN Categories c
    ON p.CategoryId = c.CategoryId
JOIN Specifications s
    ON p.ProductId = s.ProductId
WHERE p.ProductId = 101;
```

#### MongoDB document-first approach

```javascript
{
    productId: 101,
    name: "Business Laptop",
    category: "Laptops",
    price: 65000,

    specifications: {
        ramGB: 16,
        storageGB: 512,
        processor: "Intel i5"
    },

    images: [
        "laptop-front.jpg",
        "laptop-side.jpg"
    ]
}
```

MongoDB query:

```javascript
db.products.findOne({ productId: 101 })
```

The product, its specifications and its images can be retrieved together.

### 1.3 Comparison

| Feature | RDBMS | MongoDB |
| --- | --- | --- |
| Data structure | Tables | Documents |
| Record | Row | Document |
| Attribute | Column | Field |
| Data format | Relational records | BSON |
| Schema | Usually predefined | Flexible, with optional validation |
| Primary identifier | Primary key | _id |
| Relationships | Foreign keys | References or embedding |
| Joining data | SQL JOIN | $lookup or application-side queries |
| Transactions | Core capability | Single-document atomicity and supported multi-document transactions |
| Design approach | Entity relationships and access patterns | Document shape and access patterns |
| Suitable examples | Accounting, payments | Product catalogues, content, read models |

#### When does each database win?

| Business requirement | Preferred starting point | Reason |
| --- | --- | --- |
| Bank account transfers | RDBMS | Strong transactional and relational requirements |
| Financial ledger | RDBMS | Constraints, auditing and consistency |
| Product catalogue | MongoDB | Different nested product attributes |
| Product reviews | MongoDB | Independently growing records |
| Customer and billing relationships | RDBMS | Relational integrity |
| Application event logs | MongoDB | Variable event structures |
| Product detail read model | MongoDB | Data can be grouped into one document |

Decision principle: Choose a database based on the shape of the data, the expected queries, consistency requirements and operational needs—not simply because one database is newer.

### 1.4 Polyglot persistence

Polyglot persistence means using multiple database technologies within an application ecosystem, selecting each technology for the workload it handles best.
Worked example: Placing an order
1. Customer opens a product detail page.
2. Application retrieves the product from MongoDB.
3. Customer places an order.
4. Application records the order and payment in PostgreSQL or SQL Server.
5. Application publishes an event after committing the transaction, using a reliable pattern such as a transactional outbox.
6. An event consumer inserts an audit document and notification into MongoDB.
7. The customer dashboard retrieves the notification.
The order database remains the system of record for financial transactions.

#### Technical terminology

| Term | Definition |
| --- | --- |
| System of record | Authoritative source of a particular business dataset |
| Read model | Data structure optimised for reading and displaying information |
| Access pattern | The way an application repeatedly retrieves or modifies data |
| Data consistency | How accurately related data represents the current business state |
| Eventual consistency | Related copies of data converge after asynchronous updates |
| Denormalisation | Intentionally storing duplicate or grouped data to improve access patterns |
| Normalisation | Organising related data to reduce duplication and improve integrity |

## Module 2 – MongoDB architecture

### 2.1 MongoDB developer-level architecture

All three clients communicate with the same MongoDB server.

### 2.2 Components

#### mongod – MongoDB Server

The background database server process. It stores documents, manages indexes, processes queries and handles database connections.

#### mongosh – MongoDB Shell

An interactive JavaScript-based command-line environment used to execute MongoDB operations.

MongoDB Compass

A graphical desktop client used to browse collections, query documents, build aggregations and manage indexes.

mongo-express

A lightweight, browser-based database administration interface for private development environments.

MongoDB Atlas

MongoDB's managed cloud database service, with managed deployment, monitoring, networking and backup capabilities.

#### Important distinction

Installing Compass does not automatically mean that a MongoDB database server is running.

For this tutorial, Docker runs the server. Compass and mongosh are clients connecting to that server.

### 2.3 Database, collection and document

Database → Collections → Documents → Fields

| RDBMS terminology | MongoDB terminology |
| --- | --- |
| Database | Database |
| Table | Collection |
| Row | Document |
| Column | Field |
| Primary key | _id |
| JOIN | $lookup or other relationship handling |
| SQL statement | MongoDB operation |

### 2.4 JSON vs BSON

JSON (JavaScript Object Notation) is a text-based data interchange format.

```javascript
{
    "name": "Laptop",
    "price": 65000,
    "available": true
}
```

BSON (Binary JSON) is MongoDB's binary document representation. It supports additional data types such as dates, ObjectId, Decimal128 and binary data.

```javascript
{
    _id: ObjectId("507f1f77bcf86cd799439011"),
    name: "Laptop",
    price: NumberDecimal("65000.00"),
    createdAt: ISODate("2026-12-24T00:00:00Z")
}
```

| Feature | JSON | BSON |
| --- | --- | --- |
| Representation | Text | Binary |
| Date type | No native date type | Supported |
| ObjectId | No native ObjectId | Supported |
| Decimal128 | Not a distinct native type | Supported |
| Usage | API and data exchange | MongoDB storage and protocol document representation |

For currency in production, consider Decimal128 or integer minor units, rather than floating-point arithmetic. Our lab uses whole rupee amounts to simplify queries.

### 2.5 _id and ObjectId

Every document in a standard MongoDB collection requires a unique _id.

```javascript
db.products.insertOne({
    name: "Laptop",
    price: 65000
})
```

MongoDB or its client generates an ObjectId automatically when _id is not supplied.
ObjectId structure – 12 bytes
4 bytes

Timestamp

5 bytes

Random value

3 bytes

Counter

507f1f77 bcf86cd799 439011
Displayed using 24 hexadecimal characters.
You can also provide your own unique _id, such as a product code.

```javascript
db.products.insertOne({
    _id: "P101",
    name: "Laptop"
})
```

ObjectId is the common default, not a compulsory data type for every _id.

## Module 3 – Installing and running MongoDB on your laptop

Since you are using Windows 11 and already have Docker Desktop, we will run MongoDB inside a Docker container rather than installing another local database service.

### 3.1 Software requirements

| Software | Purpose | Mandatory? |
| --- | --- | --- |
| Docker Desktop | Run MongoDB containers | Yes |
| MongoDB Compass | Graphical database interface | Yes |
| Visual Studio Code | Create configuration files | Recommended |
| MongoDB Shell | Execute MongoDB commands | Available inside the container and Compass |
| mongo-express | Browser-based interface | Included in the lab |

#### Download links

- Docker Desktop
- MongoDB Compass
- MongoDB Shell – optional standalone installer
- Visual Studio Code

### 3.2 Planned local environment

| Configuration | Value |
| --- | --- |
| MongoDB image | mongo:8.0 |
| mongo-express image | mongo-express:1.0.2 |
| Database container | smartcart-mongo |
| MongoDB host port | 27017 |
| mongo-express port | 8081 |
| Database | smartcart |
| Authentication database | admin |
| Data volume | mongo-data |

### Step 1 – Start Docker Desktop

lucaf.eu

Open Docker Desktop and wait until the engine starts.

Open Windows PowerShell or Command Prompt.

```powershell
docker --version
```

```powershell
docker compose version
```

```powershell
docker ps
```

If these commands execute successfully, Docker is ready.

### Step 2 – Create the project folder

Execute:

```powershell
mkdir smartcart-mongodb
```

```powershell
cd smartcart-mongodb
```

```powershell
code .
```

If the code command is unavailable, open the folder manually using VS Code.

### Step 3 – Create the Docker Compose configuration

Create a file called compose.yaml.

```yaml
services:
  mongo:
    image: mongo:8.0
    container_name: smartcart-mongo
    restart: unless-stopped

    ports:
      - "127.0.0.1:27017:27017"

    environment:
      MONGO_INITDB_ROOT_USERNAME: admin
      MONGO_INITDB_ROOT_PASSWORD: SmartCart123

    volumes:
      - mongo-data:/data/db

  mongo-express:
    image: mongo-express:1.0.2
    container_name: smartcart-mongo-express
    restart: unless-stopped

    depends_on:
      - mongo

    ports:
      - "127.0.0.1:8081:8081"

    environment:
      ME_CONFIG_MONGODB_URL: mongodb://admin:SmartCart123@mongo:27017/?authSource=admin
      ME_CONFIG_BASICAUTH_ENABLED: "true"
      ME_CONFIG_BASICAUTH_USERNAME: trainer
      ME_CONFIG_BASICAUTH_PASSWORD: Trainer123

volumes:
  mongo-data:
```

This configuration follows the official MongoDB Docker image's Compose approach. Mongo-express should remain a private development tool. 
Docker Hub+1

#### Understanding the configuration

| Keyword | Meaning |
| --- | --- |
| services | Container definitions |
| image | Docker image used to create a container |
| container_name | Friendly container name |
| ports | Maps host ports to container ports |
| environment | Environment variables |
| volumes | Persistent storage |
| depends_on | Controls container startup order, not database readiness |
| restart | Container restart policy |
| 127.0.0.1 | Restricts the published ports to the local laptop |

The credentials are intentionally simple training credentials. Do not use them for a production or publicly accessible deployment.

### Step 4 – Start both containers

From the folder containing compose.yaml, run:

```powershell
docker compose up -d
```

Verify:

```powershell
docker compose ps
```

Illustrative output:

```text
NAME                        STATUS       PORTS
smartcart-mongo             Up           127.0.0.1:27017->27017/tcp
smartcart-mongo-express     Up           127.0.0.1:8081->8081/tcp
```

Check MongoDB logs:

```powershell
docker logs smartcart-mongo --tail 30
```

Verify that MongoDB has completed startup.

If mongo-express starts before MongoDB is ready, give the containers a little time, then run:

```powershell
docker compose restart mongo-express
```

### Step 5 – Connect using MongoDB Shell

There are three ways to use mongosh.

#### Method A – Shell inside the Docker container

This is the recommended method for the initial lab.

Execute in PowerShell:

```powershell
docker exec -it smartcart-mongo mongosh -u admin -p SmartCart123 --authenticationDatabase admin
```

Expected shell prompt:

```text
test>
```

Test connectivity:

```javascript
db.runCommand({ ping: 1 })
```

Expected result:

```javascript
{ ok: 1 }
```

Display the database names:

```text
show dbs
```

Switch database:

```text
use smartcart
```

Display the selected database:

```text
db
```

Expected result:

```text
smartcart
```

#### Method B – Standalone mongosh on Windows

If you downloaded and installed MongoDB Shell separately:

```powershell
mongosh "mongodb://admin:SmartCart123@localhost:27017/?authSource=admin"
```

#### Method C – Embedded shell in MongoDB Compass

MongoDB Compass includes an embedded mongosh, so you can run MongoDB commands from within the GUI. Multiline commands can be entered using Shift + Enter. 
MongoDB Docs

This is particularly convenient for training demonstrations.

### Step 6 – Connect MongoDB Compass

mongodb.com

1. Open MongoDB Compass.
2. Select Add New Connection or New Connection.
3. Paste the following connection URI.

```text
mongodb://admin:SmartCart123@localhost:27017/?authSource=admin
```

4. Click Connect.
5. Confirm that the databases are displayed in the left navigation pane.

#### Understanding the connection string

```text
mongodb://admin:SmartCart123@localhost:27017/?authSource=admin
```

 Username
 Password
 Server hostname and port
 Database containing the user credentials

Authentication database is not necessarily the same as the business database. In our example, credentials are stored in admin, while business data is stored in smartcart.

### Step 7 – Connect mongo-express

Open your browser:

```text
http://localhost:8081
```

Enter:

| Field | Value |
| --- | --- |
| Username | trainer |
| Password | Trainer123 |

refactorfirst.com

These are HTTP authentication credentials for the web interface, not MongoDB database credentials.

#### How the three interfaces differ

| Operation | PowerShell with mongosh | Compass | mongo-express |
| --- | --- | --- | --- |
| Connect to server | Yes | Yes | Yes |
| Query documents | MongoDB commands | Filter interface or shell | Web interface |
| Insert documents | Yes | Yes | Yes |
| Update documents | Yes | Yes | Yes |
| Create indexes | Yes | Yes | Basic administration |
| Explain query plan | Yes | Yes | Use mongosh instead |
| Build aggregation pipelines | Yes | Visual pipeline editor | Use Compass or mongosh |

### Step 8 – Create the SmartCart database

In mongosh, execute:

```text
use smartcart
```

```javascript
db.createCollection("products")
```

```text
show collections
```

Expected output:

```text
products
```

MongoDB can also create a database and collection implicitly when you insert the first document. Merely running use smartcart does not persist a database until a write or collection creation occurs.

#### Verify in MongoDB Compass

1. Refresh the database list.
2. Expand smartcart.
3. Select the products collection.
4. Open the Documents tab.
DATABASES admin

 config

 local

```text
smartcart
```

```text
 products
```

smartcart / productsDocuments

Aggregations

Indexes

Filter{}

No documents yet

Illustrative Compass layout. The actual interface varies by installed version.
Important: Compass, mongosh and mongo-express are not separate databases. They are separate clients viewing the same database. After executing a command, refresh or rerun the Compass query to see the changes.

### Step 9 – Seed a realistic dataset

Copy the entire following script into mongosh. It is intended to run once against the empty products collection.

```javascript
db.products.insertMany([
    {
        productId: "P101",
        name: "Lenovo ThinkPad",
        category: "Laptops",
        brand: "Lenovo",
        price: 65000,
        stock: 12,
        active: true,
        specifications: {
            ramGB: 16,
            storageGB: 512,
            processor: "Intel i5"
        },
        tags: ["business", "portable"],
        rating: 4.5,
        createdAt: new Date()
    },
    {
        productId: "P102",
        name: "Dell Inspiron",
        category: "Laptops",
        brand: "Dell",
        price: 55000,
        stock: 8,
        active: true,
        specifications: {
            ramGB: 8,
            storageGB: 512,
            processor: "Intel i5"
        },
        tags: ["student", "portable"],
        rating: 4.2,
        createdAt: new Date()
    },
    {
        productId: "P103",
        name: "HP Pavilion",
        category: "Laptops",
        brand: "HP",
        price: 72000,
        stock: 5,
        active: true,
        specifications: {
            ramGB: 16,
            storageGB: 1024,
            processor: "Intel i7"
        },
        tags: ["business", "performance"],
        rating: 4.7,
        createdAt: new Date()
    },
    {
        productId: "P104",
        name: "Samsung Galaxy",
        category: "Mobiles",
        brand: "Samsung",
        price: 30000,
        stock: 25,
        active: true,
        specifications: {
            ramGB: 8,
            storageGB: 128,
            batteryMAh: 5000,
            cameraMP: 50
        },
        tags: ["android", "5g"],
        rating: 4.4,
        createdAt: new Date()
    },
    {
        productId: "P105",
        name: "Apple iPhone",
        category: "Mobiles",
        brand: "Apple",
        price: 80000,
        stock: 10,
        active: true,
        specifications: {
            storageGB: 128,
            cameraMP: 48
        },
        tags: ["premium", "5g"],
        rating: 4.8,
        createdAt: new Date()
    },
    {
        productId: "P106",
        name: "Sony Headphones",
        category: "Accessories",
        brand: "Sony",
        price: 9000,
        stock: 18,
        active: true,
        specifications: {
            wireless: true,
            batteryHours: 30
        },
        tags: ["audio", "wireless"],
        rating: 4.3,
        createdAt: new Date()
    },
    {
        productId: "P107",
        name: "Logitech Mouse",
        category: "Accessories",
        brand: "Logitech",
        price: 1500,
        stock: 40,
        active: true,
        specifications: {
            wireless: true,
            dpi: 1600
        },
        tags: ["wireless", "office"],
        rating: 4.1,
        createdAt: new Date()
    },
    {
        productId: "P108",
        name: "Dell Monitor",
        category: "Monitors",
        brand: "Dell",
        price: 18000,
        stock: 0,
        active: false,
        specifications: {
            screenInches: 24,
            resolution: "1080p"
        },
        tags: ["office", "display"],
        rating: 4.0,
        createdAt: new Date()
    }
])
```

Verify the number of documents:

```javascript
db.products.countDocuments({})
```

Expected result:

```text
8
```

Display all documents:

```javascript
db.products.find()
```

#### Verify the same data in Compass

Open smartcart → products → Documents.

Set Filter to:

```javascript
{}
```

Click Find.

#### Expected seeded data

| Product | Category | Price | Stock |
| --- | --- | --- | --- |
| P101 – Lenovo ThinkPad | Laptops | 65,000 | 12 |
| P102 – Dell Inspiron | Laptops | 55,000 | 8 |
| P103 – HP Pavilion | Laptops | 72,000 | 5 |
| P104 – Samsung Galaxy | Mobiles | 30,000 | 25 |
| P105 – Apple iPhone | Mobiles | 80,000 | 10 |
| P106 – Sony Headphones | Accessories | 9,000 | 18 |
| P107 – Logitech Mouse | Accessories | 1,500 | 40 |
| P108 – Dell Monitor | Monitors | 18,000 | 0 |

Prices are in INR.

## Module 4 – CRUD operations

CRUD represents the four fundamental database operations.

**C – Create**

Insert new documents.
insertOne, insertMany

**R – Read**

Retrieve documents.
find, findOne

**U – Update**

Modify existing documents.
updateOne, updateMany, replaceOne

**D – Delete**

Remove documents.
deleteOne, deleteMany

### 4.1 insertOne() – Insert a single document

#### Business scenario

SmartCart introduces a new wireless keyboard.
Execute in mongosh

```javascript
db.products.insertOne({
    productId: "LAB001",
    name: "Wireless Keyboard",
    category: "Accessories",
    brand: "Logitech",
    price: 2500,
    stock: 20,
    active: true,
    tags: ["wireless"],
    specifications: {
        wireless: true
    },
    rating: 4.0,
    createdAt: new Date()
})
```

Expected response:

```javascript
{
    acknowledged: true,
    insertedId: ObjectId("...")
}
```

#### Verify in Compass

Enter the following in the Filter field:

```javascript
{ productId: "LAB001" }
```

Click Find.

#### Perform the same operation using Compass GUI

To experiment with a separate record:
1. Open the collection's Documents tab.
2. Click Add Data.
3. Select Insert Document.
4. Enter:

```javascript
{
    "productId": "LAB002",
    "name": "USB Mouse",
    "category": "Accessories",
    "price": 750,
    "stock": 15,
    "active": true
}
```

5. Click Insert.

Now verify the Compass-created document in mongosh:

```javascript
db.products.findOne({ productId: "LAB002" })
```

You have now demonstrated synchronization in both directions.

### 4.2 insertMany() – Insert multiple documents

```javascript
db.products.insertMany([
    {
        productId: "LAB003",
        name: "USB Cable",
        category: "Accessories",
        price: 350,
        stock: 50,
        active: true
    },
    {
        productId: "LAB004",
        name: "USB Hub",
        category: "Accessories",
        price: 1200,
        stock: 20,
        active: true
    }
])
```

Verify:

```javascript
db.products.find({
    productId: { $in: ["LAB003", "LAB004"] }
})
```

### 4.3 find() – Retrieve matching documents

Retrieve all products:

```javascript
db.products.find()
```

Retrieve laptop products:

```javascript
db.products.find({
    category: "Laptops"
})
```

#### SQL equivalent

```sql
SELECT *
FROM Products
WHERE Category = 'Laptops';
```

A find() operation returns a cursor.

A cursor represents an iterator over query results rather than requiring all results to be loaded into application memory at once.

### 4.4 findOne() – Retrieve one matching document

```javascript
db.products.findOne({
    productId: "P101"
})
```

findOne() returns one matching document or null if no match exists.

For reliable selection, use a unique identifier when you expect one specific product.

### 4.5 updateOne() – Update one document

#### Scenario

The wireless keyboard price changes from ₹2,500 to ₹2,200.

```javascript
db.products.updateOne(
    { productId: "LAB001" },
    {
        $set: {
            price: 2200
        }
    }
)
```

Expected response:

```javascript
{
    acknowledged: true,
    matchedCount: 1,
    modifiedCount: 1
}
```

| Response field | Meaning |
| --- | --- |
| acknowledged | Server acknowledged the operation |
| matchedCount | Number of documents matching the filter |
| modifiedCount | Number of documents actually changed |
| upsertedId | Identifier of a newly inserted document, when an upsert inserts |

#### Verify in Compass

Filter:

```javascript
{ productId: "LAB001" }
```

The price field should now show 2200.

#### GUI alternative

1. Find LAB001 in Compass.
2. Click the document's edit/pencil control.
3. Modify the price field.
4. Save the update.
5. Verify using findOne() in mongosh.

### 4.6 updateMany() – Update multiple documents

#### Scenario

Mark the temporary training products with a common classification.

```javascript
db.products.updateMany(
    {
        productId: { $regex: "^LAB" }
    },
    {
        $set: {
            trainingItem: true
        }
    }
)
```

Verify:

```javascript
db.products.find({
    trainingItem: true
})
```

updateMany() is atomic for each individual document, not necessarily as one all-or-nothing operation across all matched documents.

### 4.7 replaceOne() – Replace an entire document

```javascript
db.products.replaceOne(
    { productId: "LAB004" },
    {
        productId: "LAB004",
        name: "USB Type-C Hub",
        category: "Accessories",
        price: 1800,
        stock: 10,
        active: true
    }
)
```

#### updateOne + $set

Changes specified fields{
  name: "USB Hub",
  price: 1800,
  stock: 20
}

Other fields retained

#### replaceOne

Replaces document content{
  name: "USB Hub",
  price: 1800
}

Omitted fields removed

The existing _id is retained if omitted from the replacement document. You cannot change it to another value.

### 4.8 Upsert – Update or insert

Upsert means:
- Update the document if a matching document exists.
- Insert a new document if none exists.

```javascript
db.products.updateOne(
    { productId: "LAB005" },
    {
        $set: {
            name: "Web Camera",
            category: "Accessories",
            price: 3500,
            stock: 15,
            active: true
        },
        $setOnInsert: {
            createdAt: new Date()
        }
    },
    { upsert: true }
)
```

This pattern is useful for synchronizing catalogue data from an external application. Create a unique index on productId to protect against duplicate identifiers during concurrent operations.

### 4.9 deleteOne() – Delete one matching document

```javascript
db.products.deleteOne({
    productId: "LAB005"
})
```

Expected result:

```javascript
{
    acknowledged: true,
    deletedCount: 1
}
```

Verify in Compass using the same filter. It should display no matching documents.

### 4.10 deleteMany() – Delete multiple documents

We will perform the remaining update-operator experiments before deleting all the temporary lab products.

Syntax:

```javascript
db.products.deleteMany({
    productId: { $in: ["LAB003", "LAB004"] }
})
```

Warning: Never execute deleteMany({}) on an important collection unless you intentionally want to delete every document.

## Module 5 – Query operators and advanced querying

### 5.1 MongoDB Compass query interface

In mongosh, you execute complete commands:

```javascript
db.products.find({
    category: "Laptops"
})
```

In Compass, enter only the filter object:

```javascript
{ category: "Laptops" }
```

Do not enter the entire db.products.find(...) command in the Filter field.
smartcart.products

Filter{ category: "Laptops" }

Project{ name: 1, price: 1, _id: 0 }

Sort{ price: -1 }

Skip0

Limit2

Find

Example query bar values and expected resultsHP Pavilion

₹72,000

Lenovo ThinkPad

₹65,000

Compass allows the filter, projection, sorting and pagination parameters to be set separately through its query bar and options. 
MongoDB Docs+2

### 5.2 Comparison operators

| Operator | Meaning | SQL equivalent |
| --- | --- | --- |
| $eq | Equal to | = |
| $ne | Not equal to | <> |
| $gt | Greater than | > |
| $gte | Greater than or equal to | >= |
| $lt | Less than | < |
| $lte | Less than or equal to | <= |
| $in | Matches a value in a list | IN |
| $nin | Does not match values in a list | NOT IN with different missing-value semantics |

#### Example 1 – $eq

Find laptops.

```javascript
db.products.find({
    category: { $eq: "Laptops" }
})
```

Short form:

```javascript
db.products.find({ category: "Laptops" })
```

#### Example 2 – $ne

Find products that are not laptops.

```javascript
db.products.find({
    category: { $ne: "Laptops" }
})
```

#### Example 3 – $gt

Products costing more than ₹50,000.

```javascript
db.products.find({
    price: { $gt: 50000 }
})
```

#### Example 4 – $gte

Products costing ₹65,000 or more.

```javascript
db.products.find({
    price: { $gte: 65000 }
})
```

#### Example 5 – $lt

Products costing less than ₹10,000.

```javascript
db.products.find({
    price: { $lt: 10000 }
})
```

#### Example 6 – $lte

Products with five or fewer units in stock.

```javascript
db.products.find({
    stock: { $lte: 5 }
})
```

#### Example 7 – Range query

Products priced between ₹20,000 and ₹70,000, inclusive.

```javascript
db.products.find({
    price: {
        $gte: 20000,
        $lte: 70000
    }
})
```

#### Example 8 – $in

Find products from Lenovo, Dell or HP.

```javascript
db.products.find({
    brand: {
        $in: ["Lenovo", "Dell", "HP"]
    }
})
```

#### Example 9 – $nin

Find products that do not belong to these categories.

```javascript
db.products.find({
    category: {
        $nin: ["Laptops", "Mobiles"]
    }
})
```

Unlike a conventional SQL comparison, $ne and $nin can also match documents where the field is absent. Use $exists: true when missing fields should be excluded.

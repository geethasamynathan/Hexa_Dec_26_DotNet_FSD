# SmartCart – MongoDB Practical Training Notes

## 1. Business use case

SmartCart is an e-commerce application that maintains a product catalogue of laptops, mobiles and accessories. Administrators insert products, update prices and stock, activate or deactivate products, manage specifications and tags, filter and sort the catalogue, paginate results and remove discontinued products.

These notes consolidate the recorded mongosh commands, correct syntax mistakes and remove repeated commands. Sample data and results are illustrative, not a snapshot of the live database. Run mutation commands selectively in your training database, not as a production script.

## 2. MongoDB database structure

```text
MongoDB Server
└── smartcart (database)
    └── products (collection)
        ├── P101 — Lenovo ThinkPad (document)
        ├── P102 — Dell Inspiron (document)
        └── P103 — Product P103 (document)
```

| Relational database | MongoDB |
|---|---|
| Database | Database |
| Table | Collection |
| Row | Document |
| Column | Field |
| Primary key | _id |
| JOIN | $lookup or embedding/referencing |

## 3. Database and collection commands

Display databases, select the SmartShop demo database, insert a sample product and list its collections:

```javascript
show dbs
use SmartShop
db.products.insertOne({name:"Laptop", price:56000, stock:10})
show collections
db.products.find()
```

MongoDB creates a database when data is first stored or a collection is created. Switch to the actual SmartCart lab:

```javascript
use smartcart
db.createCollection("products")
show collections
db.products.find()
```

Create the collection only if it does not already exist.

## 4. Inserting documents

- **insertOne()** inserts a single document.
- **insertMany()** inserts multiple documents in one operation.

The original insertMany history was incomplete. Here is a corrected sample using the Lenovo and Dell products from the training exercises. Do not reinsert them if already present.

```javascript
db.products.insertMany([
  {
    productId:"P101",
    name:"Lenovo ThinkPad",
    category:"Laptops",
    brand:"Lenovo",
    price:65000,
    stock:12,
    active:true,
    specifications:{ramGB:16, storageGB:512, processor:"Intel i5"},
    tags:["business","portable"],
    rating:4.5,
    createdAt:new Date()
  },
  {
    productId:"P102",
    name:"Dell Inspiron",
    category:"Laptops",
    brand:"Dell",
    price:55000,
    stock:8,
    active:true,
    specifications:{ramGB:8, storageGB:512, processor:"Intel i5"},
    tags:["student","portable"],
    rating:4.2,
    createdAt:new Date()
  }
])
```

### Anatomy of a document

| Field | Data type | Sample |
|---|---|---|
| productId | String | P101 |
| price | Number | 65000 |
| active | Boolean | true |
| specifications | Embedded document | {ramGB:16, storageGB:512} |
| tags | Array | ["business","portable"] |
| createdAt | Date | new Date() |
| _id | Unique identifier | Automatically generated ObjectId by default |

Use the same spelling for field names, e.g. rating instead of alternating between rating and ratings.

## 5. Reading documents

### Count documents

```javascript
db.products.countDocuments({})
db.products.countDocuments({category:"Laptops"})
```

Method names are case-sensitive: countDocuments(), not countdocuments().

### Find documents

```javascript
db.products.find()
db.products.find({productId:"P101"})
db.products.findOne({productId:"P101"})
db.products.find({category:"Laptops"})
```

| find() | findOne() |
|---|---|
| Returns a cursor | Returns a document or null |
| Multiple matching records | First matching record |
| Supports cursor sort, skip, limit | Useful for retrieving an individual record |

### Case-sensitive search

```javascript
db.products.find({productId:"p103"})
db.products.find({productId:"P103"})
db.products.find({productId:{$regex:"^P103$", $options:"i"}})
```

Under default case-sensitive comparison, p103 and P103 are different. The last query ignores case.

## 6. Updating documents

### updateOne() and $set

Scenario: Change the price of P103 to ₹78,000.

```javascript
db.products.updateOne({productId:"P103"}, {$set:{price:78000}})
db.products.find({productId:"P103"})
```

Only the price changes; all other fields remain intact. A filter containing P1013 will not match P103.

Sample response:

```javascript
{
  acknowledged:true,
  insertedId:null,
  matchedCount:1,
  modifiedCount:1,
  upsertedCount:0
}
```

| Property | Meaning |
|---|---|
| acknowledged | Write operation acknowledged |
| insertedId | Inserted identifier if applicable in shell output |
| matchedCount | Number of matching documents |
| modifiedCount | Number of documents actually modified |
| upsertedCount | Number inserted through upsert |

matchedCount 0 means the filter did not match. matchedCount 1 and modifiedCount 0 can mean the requested value already exists.

### updateMany()

Scenario: Temporarily deactivate all laptops, verify and reactivate them. Add a trainingItem field.

```javascript
db.products.updateMany({category:{$regex:"^Lap"}}, {$set:{active:false}})
db.products.find({category:{$regex:"^Lap"}})
db.products.updateMany({category:{$regex:"^Lap"}}, {$set:{active:true}})
db.products.find({category:{$regex:"^Lap"}})
db.products.updateMany({category:{$regex:"^Lap"}}, {$set:{trainingItem:true}})
```

updateOne updates the first match; updateMany updates every match. $set creates a field if absent.

## 7. Replacing a document

Scenario: Replace existing product P108 with a USB-Type-C Hub.

```javascript
db.products.replaceOne(
  {productId:"P108"},
  {productId:"LAB004", name:"USB-Type-C Hub",
   category:"Accessories", price:1800, stock:10, active:true}
)
```

| $set | replaceOne() |
|---|---|
| Partial update | Full document replacement |
| Preserves other fields | Removes omitted fields except immutable _id |
| Used for changing selected attributes | Used for replacing the full record |

If P108 does not exist, LAB004 is not inserted unless upsert is enabled.

## 8. Upsert operations

Upsert = Update + Insert. Update the webcam product if it exists; otherwise insert it.

```javascript
db.products.updateOne(
  {productId:"LAB005"},
  {
    $set:{name:"web camera", category:"Accessories", price:3500, stock:15, active:true},
    $setOnInsert:{createdAt:new Date()}
  },
  {upsert:true}
)
```

```text
Search LAB005
├── Found:     apply $set
└── Not found: insert using filter equality, $set and $setOnInsert
```

$setOnInsert applies only when the upsert inserts a new document. upsert:true enables insertion when the filter has no match.

## 9. Deleting documents

Scenario: Remove a discontinued webcam.

```javascript
db.products.deleteOne({productId:"LAB005"})
db.products.findOne({productId:"LAB005"})
```

Example result: {acknowledged:true, deletedCount:1}. The verification returns null if no other document with the same productId exists.

## 10. Comparison operators

| Operator | Meaning |
|---|---|
| $eq | Equal to |
| $ne | Not equal to |
| $gt | Greater than |
| $gte | Greater than or equal to |
| $lt | Less than |
| $lte | Less than or equal to |
| $in | Matches any requested value |
| $nin | Does not match any requested value |

```javascript
// Equal to
db.products.find({category:{$eq:"Laptops"}})
db.products.find({category:"Laptops"})

// Not equal to (also matches missing category)
db.products.find({category:{$ne:"Laptops"}})

// Costing more than ₹50,000
db.products.find({price:{$gt:50000}})

// Inclusive price range
db.products.find({price:{$gte:20000, $lte:70000}})

// Lenovo or HP
db.products.find({brand:{$in:["Lenovo","HP"]}})

// Laptops or Mobiles
db.products.find({category:{$in:["Laptops","Mobiles"]}})
```

### Price range practice

For ₹20,000–₹70,000 inclusive:

| Sample product | Price | Match? |
|---|---:|---|
| USB-Type-C Hub | 1,800 | No |
| Dell Inspiron | 55,000 | Yes |
| Lenovo ThinkPad | 65,000 | Yes |
| Product P103 | 78,000 | No |

Try changing the lower and upper bounds and predict the matches before running the query.

## 11. Logical operators

### $and

Retrieve active laptops below ₹70,000.

```javascript
db.products.find({
  $and:[{category:"Laptops"}, {active:true}, {price:{$lt:70000}}]
})

// Equivalent implicit AND
db.products.find({category:"Laptops", active:true, price:{$lt:70000}})
```

All conditions must be true.

### $or

Retrieve Mobiles or Laptops.

```javascript
db.products.find({$or:[{category:"Mobiles"}, {category:"Laptops"}]})
db.products.find({category:{$in:["Mobiles","Laptops"]}})
```

At least one condition must be true. Use $or (letter O), not $0r (zero).

## 12. Querying nested documents

An embedded document is a document stored inside another document. Use dot notation to access nested fields.

```text
P101 — Lenovo ThinkPad
├── price: 65000
├── category: Laptops
└── specifications
    ├── ramGB: 16
    ├── storageGB: 512
    └── processor: Intel i5
```

```javascript
// Check presence of a nested field (including null)
db.products.find({"specifications.ramGB":{$exists:true}})

// Laptops with at least 16 GB RAM
db.products.find({category:"Laptops", "specifications.ramGB":{$gte:16}})
```

Expected sample match: Lenovo ThinkPad.

## 13. Regular expressions — $regex

```javascript
db.products.find({name:{$regex:"^Dell"}})
db.products.find({name:{$regex:"^Dell", $options:"i"}})
```

| Pattern | Meaning | Example |
|---|---|---|
| ^Dell | Starts with Dell | Dell Inspiron |
| Hub$ | Ends with Hub | USB-Type-C Hub |
| Think | Contains Think | Lenovo ThinkPad |
| ^Lap | Starts with Lap | Laptops |
| ^Dell$ | Exact pattern match | Dell |
| $options:"i" | Ignore case | Dell, dell, DELL |

### Examples for practice

```javascript
db.products.find({name:{$regex:"Hub$"}})
db.products.find({name:{$regex:"Think"}})
db.products.find({name:{$regex:"^HP"}})
```

Sample names Dell Inspiron, DELL Latitude and dell XPS all match ^Dell with the i option.

**Corrections:** db.produts is a spelling error; use db.products. The operator is $regex, not regex. Without the dollar prefix it is treated as an ordinary field in an embedded document.

## 14. Querying arrays

```javascript
// Contains portable
db.products.find({tags:"portable"})

// Contains both business AND portable
db.products.find({tags:{$all:["business","portable"]}})

// Contains business OR portable
db.products.find({tags:{$in:["business","portable"]}})
```

| Product tags | $all | $in |
|---|---|---|
| business, portable | Yes | Yes |
| student, portable | No | Yes |
| business, premium | No | Yes |
| gaming, premium | No | No |

## 15. Array of embedded documents — $elemMatch

Scenario: Product P104 has different stock counts for Black and Blue variants. The original command inserted another P104. Update the existing product instead to avoid duplicate product IDs.

```javascript
db.products.updateOne(
  {productId:"P104"},
  {$set:{variants:[{color:"Black", stock:0},{color:"Blue", stock:10}]}}
)
```

| Variant | Stock | Status |
|---|---:|---|
| Black | 0 | Out of stock |
| Blue | 10 | In stock |

```javascript
// Black with positive stock: P104 does not match
db.products.find({variants:{$elemMatch:{color:"Black", stock:{$gt:0}}}})

// Black including zero stock: P104 matches
db.products.find({variants:{$elemMatch:{color:"Black", stock:{$gte:0}}}})

// Blue with at least one unit: P104 matches
db.products.find({variants:{$elemMatch:{color:"Blue", stock:{$gte:1}}}})
```

$elemMatch ensures all conditions match the same array element. Try Black/Blue with stock thresholds 0, 1 and 11.

## 16. Combining filtering and sorting

Scenario: Customers need mobiles costing no more than ₹33,000 that are in stock, ordered from cheapest to most expensive.

```javascript
db.products.find({
  category:"Mobiles",
  price:{$lte:33000},
  stock:{$gt:0}
}).sort({price:1})
```

```text
All products → Category Mobiles → Price ≤ 33000 → Stock > 0
              → Sort by price ascending → Results
```

This is a conceptual logical flow; MongoDB's optimizer chooses the actual execution strategy.

Premium mobiles costing at least ₹33,000:

```javascript
db.products.find({
  category:"Mobiles",
  price:{$gte:33000},
  stock:{$gt:0}
}).sort({price:1})
db.products.find({category:"Mobiles"})
```

## 17. Projection — Selecting specific fields

### Inclusion projection

```javascript
db.products.find(
  {category:"Laptops"},
  {name:1, price:1, stock:1, _id:0}
)
```

Illustrative output:

```javascript
[
  {name:"Lenovo ThinkPad", price:65000, stock:12},
  {name:"Dell Inspiron", price:55000, stock:8}
]
```

Include rating:

```javascript
db.products.find(
  {category:"Laptops"},
  {name:1, price:1, stock:1, rating:1, _id:0}
)
```

### Exclusion projection

```javascript
db.products.find({}, {specifications:0, tags:0})
```

| Projection value | Meaning |
|---|---|
| 1 | Include |
| 0 | Exclude |
| _id:0 | Exclude document identifier |

Do not mix inclusion and exclusion of ordinary fields. _id is an exception. Use 1 and 0 consistently instead of 2.

Incorrect: db.products.find({}, {name:1, price:1, rating:0})

Correct:

```javascript
db.products.find({}, {name:1, price:1, _id:0})
```

Practice selecting name, category, price, stock, rating or tags in different combinations.

## 18. Sorting documents

```javascript
db.products.find().sort({price:1})
db.products.find().sort({price:-1})
db.products.find().sort({category:1, price:-1, _id:1})
```

1 means ascending; -1 means descending. Multiple sort fields are applied in the specified order: category ascending, price descending within category, then _id ascending to break ties.

| Ascending sample | Price | Descending sample | Price |
|---|---:|---|---:|
| USB-Type-C Hub | 1800 | Product P103 | 78000 |
| Dell Inspiron | 55000 | Lenovo ThinkPad | 65000 |
| Lenovo ThinkPad | 65000 | Dell Inspiron | 55000 |
| Product P103 | 78000 | USB-Type-C Hub | 1800 |

## 19. Pagination — limit() and skip()

```javascript
// Top three most expensive
db.products.find().sort({price:-1, _id:1}).limit(3)

// Next three
db.products.find().sort({price:-1, _id:1}).skip(3).limit(3)
```

Formula: skip = (page number - 1) × page size.

| Page | Page size | skip() | limit() | Requested positions |
|---:|---:|---:|---:|---|
| 1 | 3 | 0 | 3 | 1–3 |
| 2 | 3 | 3 | 3 | 4–6 |
| 3 | 3 | 6 | 3 | 7–9 |
| 2 | 5 | 5 | 5 | 6–10 |
| 3 | 10 | 20 | 10 | 21–30 |

Using _id as a final sort key provides stable ordering when other sort values tie. Actual result count may be smaller than the requested page size.

## 20. Advanced update operators

### $unset — Remove a field

```javascript
db.products.updateOne({productId:"P104"}, {$unset:{variants:""}})
db.products.updateOne({productId:"LAB004"}, {$unset:{name:""}})
```

$unset removes the actual field. Restore the product name after the training demonstration:

```javascript
db.products.updateOne({productId:"LAB004"}, {$set:{name:"USB-Type-C Hub"}})
```

### $inc — Increment or decrement a numeric value

```javascript
db.products.updateOne({productId:"LAB004"}, {$inc:{stock:5}})
db.products.updateOne({productId:"LAB004"}, {$inc:{stock:-2}})
```

Stock 10 → 15 → 13 when run once in sequence. A real inventory workflow should enforce nonnegative stock atomically (for example, include stock:{$gte:2} in the decrement filter).

### $push — Append an array value

```javascript
db.products.updateOne({productId:"LAB004"}, {$push:{tags:"office"}})
```

$push appends a value and can create an array if the field is absent. Repeating this operation can introduce duplicates.

### $pull — Remove matching array values

```javascript
db.products.updateOne({productId:"LAB004"}, {$pull:{tags:"office"}})
```

$pull removes all matching array values.

### Verify updates

```javascript
db.products.findOne({productId:"LAB004"})
```

| Example state | Stock | Tags |
|---|---:|---|
| Initial | 10 | [] |
| After $inc: 5 | 15 | [] |
| After $inc: -2 | 13 | [] |
| After $push office | 13 | ["office"] |
| After $pull office | 13 | [] |

These are illustrative outcomes; your live stock and tags depend on prior updates.

## 21. Common errors and troubleshooting

| Incorrect command or syntax | Correct command or syntax | Reason |
|---|---|---|
| db.produts.find() | db.products.find() | Collection spelling |
| countdocuments() | countDocuments() | Case-sensitive method name |
| productId="P103" | productId:"P103" | Object syntax |
| productId:"p103" | productId:"P103" | Case-sensitive comparison |
| regex:"^Lap" | $regex:"^Lap" | Missing operator prefix |
| $0r | $or | Zero rather than letter O |
| "category:"Mobiles" | "category":"Mobiles" | Incorrect quotation marks |
| Extra closing braces | Balance braces | Syntax error |
| Missing closing bracket | Close arrays with ] | Invalid array syntax |
| Mixed projection 1 and 0 | Use inclusion or exclusion | Invalid projection |
| ratings vs rating | Use a consistent field name | Field mismatch |
| Insert existing productId | Update existing product | Potential duplicates |
| productId:"P1013" | Verify actual productId | Incorrect filter |

### Detect and prevent duplicate product IDs

```javascript
db.products.aggregate([
  {$group:{_id:"$productId", count:{$sum:1}}},
  {$match:{count:{$gt:1}}}
])
```

Investigate and resolve duplicates and missing product IDs before creating a unique index. Do not delete records blindly.

```javascript
db.products.createIndex({productId:1}, {unique:true})
```

Index creation fails if existing documents violate uniqueness.

## 22. MongoDB quick reference

| Operation | Command |
|---|---|
| List databases | show dbs |
| Select database | use smartcart |
| List collections | show collections |
| Create collection | db.createCollection() |
| Insert a record | insertOne() |
| Insert many records | insertMany() |
| Retrieve records | find() |
| Retrieve one record | findOne() |
| Count records | countDocuments() |
| Update one record | updateOne() |
| Update many records | updateMany() |
| Replace document | replaceOne() |
| Delete one record | deleteOne() |
| Update or insert | upsert:true |
| Modify field | $set |
| Set only on insertion | $setOnInsert |
| Remove field | $unset |
| Increment value | $inc |
| Append array value | $push |
| Remove array value | $pull |
| Match array values | $all, $in |
| Match same array element | $elemMatch |
| Search pattern | $regex |
| Check field presence | $exists |
| Logical operators | $and, $or |
| Comparison operators | $eq, $ne, $gt, $gte, $lt, $lte, $in, $nin |
| Select fields | Projection |
| Sort | sort() |
| Limit records | limit() |
| Skip records | skip() |

## 23. Participant practical exercises

| No. | Business requirement | Concept |
|---:|---|---|
| 1 | Retrieve all active laptops | Filtering |
| 2 | Find laptops with at least 16 GB RAM | Dot notation |
| 3 | Retrieve products priced between ₹30,000 and ₹80,000 | Comparison |
| 4 | Search for Dell products ignoring letter case | Regex |
| 5 | Retrieve Lenovo and HP products | $in |
| 6 | Find products having both business and portable tags | $all |
| 7 | Find Blue variants with available stock | $elemMatch |
| 8 | Display only product name and price | Projection |
| 9 | Retrieve five most expensive products | Sort and limit |
| 10 | Retrieve records 6 to 10 | Pagination |
| 11 | Increase stock of a selected product by 20 | $inc |
| 12 | Append a premium tag | $push |
| 13 | Remove premium tag | $pull |
| 14 | Update a product or insert if absent | Upsert |
| 15 | Identify duplicate product IDs | Aggregation |

---

**Training note:** The interactive examples in the chat version are represented here as static tables, query examples and practice tasks so the Markdown remains portable. Incomplete queries were corrected, duplicates consolidated and examples added where necessary. No live database connection or execution was performed.

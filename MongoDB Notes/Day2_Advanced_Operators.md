# MongoDB Day 2 — Advanced Query and Update Operators
## SmartCart Product Inventory | Practical Training Notes

**Environment:** MongoDB Shell (mongosh)  
**Collection:** `products_day2`  
**Database:** `test` (as shown in the supplied shell history)

---

## 1. Business scenario

SmartCart maintains product inventory across laptops, mobiles and accessories. The inventory team needs to find products requiring replenishment, identify missing warranty information, calculate inventory value, apply discounts and maintain update timestamps.

### Learning objectives

- Use logical, comparison, element and array query operators.
- Distinguish missing fields from explicit null values.
- Compare two fields and perform calculations using `$expr`.
- Modify existing documents using `$set`, `$mul`, `$rename` and `$currentDate`.
- Interpret MongoDB update results and troubleshoot collection names and operator spelling.

## 2. Select the database and create the collection

```javascript
db.getName()
use test
show collections
db.createCollection("products_day2")
```

| Command | Purpose |
|---|---|
| `db.getName()` | Displays the current database name. |
| `use test` | Switches to the database used in this demonstration. |
| `show collections` | Lists collections in the selected database. |
| `db.createCollection("products_day2")` | Creates the collection for today's lab. |

If the collection already exists, do not recreate or reinsert the same sample data unnecessarily. The following results assume one copy of each of the six sample products and the original values shown below.

## 3. Insert sample documents

The multiline insert command in the shell history is reconstructed below in normal execution order.

```javascript
db.products_day2.insertMany([
  {
    productId: "P201",
    name: "Lenovo ThinkPad",
    category: "Laptops",
    brand: "Lenovo",
    price: 65000,
    stock: 12,
    reorderLevel: 5,
    active: true,
    rating: 4.5,
    warrantyMonths: 24,
    specifications: { ramGB: 16, storageGB: 512 },
    tags: ["business", "portable"],
    variants: [
      { color: "Black", stock: 7 },
      { color: "Silver", stock: 5 }
    ]
  },
  {
    productId: "P202",
    name: "Dell Inspiron",
    category: "Laptops",
    brand: "Dell",
    price: 55000,
    stock: 3,
    reorderLevel: 5,
    active: true,
    rating: 4.2,
    warrantyMonths: 12,
    specifications: { ramGB: 8, storageGB: 512 },
    tags: ["student", "portable", "budget"]
  },
  {
    productId: "P203",
    name: "Samsung Galaxy",
    category: "Mobiles",
    brand: "Samsung",
    price: 30000,
    stock: 0,
    reorderLevel: 5,
    active: false,
    rating: 4.4,
    warrantyMonths: null,
    specifications: { ramGB: 8, batteryMAh: 5000 },
    tags: ["android", "5g"]
  },
  {
    productId: "P204",
    name: "Sony Headphones",
    category: "Accessories",
    brand: "Sony",
    price: 9000,
    stock: 18,
    reorderLevel: 10,
    active: true,
    rating: 4.3,
    specifications: { wireless: true, batteryHours: 30 },
    tags: ["audio", "wireless"]
  },
  {
    productId: "P205",
    name: "Apple iPhone",
    category: "Mobiles",
    brand: "Apple",
    price: 80000,
    stock: 10,
    reorderLevel: 3,
    active: true,
    rating: 4.8,
    warrantyMonths: 12,
    specifications: { storageGB: 256, cameraMP: 48 },
    tags: ["premium", "5g"]
  },
  {
    productId: "P206",
    name: "Logitech Mouse",
    category: "Accessories",
    brand: "Logitech",
    price: 1500,
    stock: 4,
    reorderLevel: 5,
    active: true,
    rating: 4.1,
    specifications: { wireless: true, dpi: 1600 },
    tags: ["office", "wireless", "budget"]
  }
])
```

**Explanation:** `insertMany()` inserts multiple documents in a single call. The outer array contains six product documents. MongoDB generates a unique `_id` for each document if one is not supplied.

### Sample data at a glance

| ID | Product | Category | Price (₹) | Stock | Reorder level | Warranty |
|---|---|---|---:|---:|---:|---|
| P201 | Lenovo ThinkPad | Laptops | 65,000 | 12 | 5 | 24 months |
| P202 | Dell Inspiron | Laptops | 55,000 | 3 | 5 | 12 months |
| P203 | Samsung Galaxy | Mobiles | 30,000 | 0 | 5 | Explicit null |
| P204 | Sony Headphones | Accessories | 9,000 | 18 | 10 | Missing |
| P205 | Apple iPhone | Mobiles | 80,000 | 10 | 3 | 12 months |
| P206 | Logitech Mouse | Accessories | 1,500 | 4 | 5 | Missing |

Embedded documents such as `specifications` store related product properties, while `tags` and `variants` are arrays. The warranty field illustrates MongoDB's flexible document schema.

## 4. Count the inserted documents

```javascript
db.products_day2.countDocuments({})
```

**Explanation:** The empty filter `{}` matches every document. `countDocuments()` returns the number of matching documents.

**Expected result:** `6`.

## 5. Logical and comparison operators

### 5.1. $not — Negate a condition

**Requirement:** Find products whose price is not greater than ₹50,000.

```javascript
db.products_day2.find({price: {$not: {$gt: 50000}}})
```

- `$gt: 50000` means greater than 50,000.
- `$not` reverses the field-level condition.
- For the numeric prices in this dataset, the result contains prices less than or equal to 50,000.
- In general, `$not` may also match documents where the field is missing; it is not universally equivalent to `$lte`.

**Expected products:** P203, P204, P206.

### 5.2. $nor — Match none of the supplied conditions

**Requirement:** Find products that are neither laptops nor mobiles.

```javascript
db.products_day2.find({
  $nor: [
    {category: "Laptops"},
    {category: "Mobiles"}
  ]
})
```

**Explanation:** `$nor` takes an array of query conditions and matches documents for which every listed condition is false.

**Expected products:** P204, P206 (Accessories).

| Operator | Meaning |
|---|---|
| `$not` | Negates a field-level expression. |
| `$nor` | Matches none of the query conditions in an array. |

### 5.3. $lt — Less than a fixed value

**Requirement:** Find products with fewer than five units in stock.

```javascript
db.products_day2.find({stock: {$lt: 5}})
```

**Expected products:** P202 (3), P203 (0), P206 (4).

The comparison is strictly less than five. A stock of exactly five is excluded.

## 6. Element operators and null handling

### 6.1. $type — Find fields by BSON type

**Requirement:** Find products that have a numeric warranty duration.

```javascript
db.products_day2.find({warrantyMonths: {$type: "number"}})
```

**Explanation:** The `number` alias matches numeric BSON types, including integer, long, double and decimal. Explicit null values and missing fields are excluded.

**Expected products:** P201, P202, P205.

### 6.2. Detect incorrectly stored prices

```javascript
db.products_day2.find({price: {$type: "string"}})
```

**Explanation:** Matches a price stored as a string, such as `"65000"`, rather than a number. Useful for data quality checks.

**Expected result:** No documents, because all six sample prices are numeric.

### 6.3. Query for null

```javascript
db.products_day2.find({warrantyMonths: null})
```

**Explanation:** An equality query using null matches documents where the field is explicitly null **or** the field is absent.

**Expected products:** P203, P204, P206.

### 6.4. $exists: false — Find missing fields

```javascript
db.products_day2.find({warrantyMonths: {$exists: false}})
```

**Explanation:** Matches documents that do not contain the warranty field. An explicitly null field still exists.

**Expected products:** P204, P206.

### 6.5. $exists: true and $ne: null — Find present and non-null fields

```javascript
db.products_day2.find({
  warrantyMonths: {$exists: true, $ne: null}
})
```

- `$exists: true` checks that the field is present.
- `$ne: null` excludes null values.
- Conditions on the same field are combined with an implicit AND.

**Expected products:** P201, P202, P205.

This does not guarantee a numeric type; use `$type: "number"` when the value must be numeric.

### 6.6. Additional verification — Explicit null only

```javascript
db.products_day2.find({warrantyMonths: {$type: "null"}})
```

**Expected product:** P203.

### Null versus missing: comparison

| Product | Warranty field | Equality to null | $exists: false | Present and non-null |
|---|---|---|---|---|
| P201 | 24 | No | No | Yes |
| P202 | 12 | No | No | Yes |
| P203 | null | Yes | No | No |
| P204 | Absent | Yes | Yes | No |
| P205 | 12 | No | No | Yes |
| P206 | Absent | Yes | Yes | No |

## 7. Array operator: $size

**Requirement:** Find products that have exactly three tags.

```javascript
db.products_day2.find({tags: {$size: 3}})
```

**Explanation:** `$size` matches arrays of exactly the specified length. It does not match arrays with more or fewer elements.

**Expected products:** P202 and P206.

- P202: student, portable, budget
- P206: office, wireless, budget

## 8. Arithmetic query operator: $mod

### 8.1. Find products with even stock quantities

```javascript
db.products_day2.find({stock: {$mod: [2, 0]}})
```

**Syntax:** `{field: {$mod: [divisor, remainder]}}`

When stock is divided by 2, the remainder must be zero.

**Expected products:** P201 (12), P203 (0), P204 (18), P205 (10), P206 (4).

Zero is included because its remainder when divided by 2 is zero.

### 8.2. Find products with positive even stock

```javascript
db.products_day2.find({
  stock: {$gt: 0, $mod: [2, 0]}
})
```

Both conditions must be satisfied: stock must be greater than zero and even.

**Expected products:** P201, P204, P205, P206.

## 9. Expression operator: $expr

`$expr` allows aggregation expressions to be used inside a query filter. It is particularly useful when comparing field values within a document.

### 9.1. Compare stock with each product's reorder level

**Requirement:** Find products that need replenishment.

```javascript
db.products_day2.find({
  $expr: {$lt: ["$stock", "$reorderLevel"]}
})
```

| Expression | Meaning |
|---|---|
| `$expr` | Evaluates an expression for each document. |
| `$lt` | Tests whether the first expression is smaller than the second. |
| `"$stock"` | References the stock field value. |
| `"$reorderLevel"` | References the reorder level field value. |

**Expected products:**

| Product | Stock | Reorder level | Replenishment required? |
|---|---:|---:|---|
| P202 | 3 | 5 | Yes |
| P203 | 0 | 5 | Yes |
| P206 | 4 | 5 | Yes |

The fixed query `{stock: {$lt: 5}}` happens to return the same products in this dataset, but `$expr` evaluates each product's own reorder threshold. The two queries need not agree for different data.

### 9.2. Calculate inventory value using $multiply

**Requirement:** Identify products with stock value greater than ₹1,00,000.

```javascript
db.products_day2.find({
  $expr: {
    $gt: [
      {$multiply: ["$price", "$stock"]},
      100000
    ]
  }
})
```

Formula: **Inventory value = price × stock**

| Product | Price (₹) | Stock | Inventory value (₹) | Matches? |
|---|---:|---:|---:|---|
| P201 | 65,000 | 12 | 7,80,000 | Yes |
| P202 | 55,000 | 3 | 1,65,000 | Yes |
| P203 | 30,000 | 0 | 0 | No |
| P204 | 9,000 | 18 | 1,62,000 | Yes |
| P205 | 80,000 | 10 | 8,00,000 | Yes |
| P206 | 1,500 | 4 | 6,000 | No |

**Expected products:** P201, P202, P204, P205.

This query filters documents using the calculated value; it does not create or persist an inventoryValue field.

## 10. Update individual documents using updateOne()

General syntax:

```javascript
db.collection.updateOne(
  { /* filter */ },
  { /* update operators */ }
)
```

`updateOne()` modifies at most one matching document. If several products share the same productId, only one is updated. Use a unique identifier for reliable targeting.

### 10.1. $set — Create or update offerPrice

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {$set: {offerPrice: 65000}}
)
```

**Explanation:** `$set` creates the field if absent or replaces its existing value.

Verify:

```javascript
db.products_day2.find({productId: "P201"})
```

Expected relevant fields:

```javascript
{ productId: "P201", price: 65000, offerPrice: 65000 }
```

The existing price is not changed.

### 10.2. $mul — Multiply an existing field

**Requirement:** Apply a 10% discount to the offer price.

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {$mul: {offerPrice: 0.90}}
)
```

Calculation: 65,000 × 0.90 = **58,500**.

Verify:

```javascript
db.products_day2.find({productId: "P201"})
```

Expected relevant fields:

```javascript
{ productId: "P201", price: 65000, offerPrice: 58500 }
```

**Important:** Running this command repeatedly compounds the discount. It is not idempotent. If the target field does not exist, `$mul` creates it with numeric zero, so verify the starting value first.

### 10.3. $set — Record lowest supplier quote

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {$set: {lowestQuote: 60000}}
)
```

Verify:

```javascript
db.products_day2.find({productId: "P201"})
```

Expected relevant fields:

```javascript
{
  productId: "P201",
  price: 65000,
  offerPrice: 58500,
  lowestQuote: 60000
}
```

### 10.4. $rename — Rename an existing field

**Requirement:** Rename offerPrice to discountedPrice without changing the price value.

The query attempted in class:

```javascript
db.products.updateOne(
  {productId: "P201"},
  {$rename: {offerPrice: "discountedPrice"}}
)
```

Observed output:

```javascript
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 0,
  modifiedCount: 0,
  upsertedCount: 0
}
```

**Root cause:** The inserted products were stored in **products_day2**, but the update targeted **products**. The filter matched no document in that collection.

Troubleshooting queries used:

```javascript
db.products.findOne({productId: "P201"})
db.products_day2.find({productId: "P201"})
```

In the supplied lab, P201 is stored in products_day2; the failed update result establishes that P201 did not match in products at that time.

Correct command:

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {$rename: {offerPrice: "discountedPrice"}}
)
```

Verify:

```javascript
db.products_day2.find({productId: "P201"})
```

| Before | After |
|---|---|
| offerPrice: 58500 | discountedPrice: 58500 |
| price: 65000 | price: 65000 |
| lowestQuote: 60000 | lowestQuote: 60000 |

The original offerPrice field is removed and discountedPrice receives its value. If the old field is absent, the rename is a no-op. If the destination field already exists, its value is replaced.

### 10.5. $currentDate — Store the current update date

The attempted query used incorrect capitalization:

```javascript
// Incorrect — do not execute
db.products_day2.updateOne(
  {productId: "P201"},
  {$set: {active: true}, $currentDAte: {updatedAt: true}}
)
```

MongoDB operator names are case-sensitive. The correct name is `$currentDate`.

Correct command:

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {
    $set: {active: true},
    $currentDate: {updatedAt: true}
  }
)
```

**Explanation:**

- The filter selects P201.
- `$set` makes the product active.
- `$currentDate` creates or updates updatedAt with the current server date and time (BSON Date).
- Multiple update operators can be used in one update document.

Verify:

```javascript
db.products_day2.find({productId: "P201"})
```

Expected relevant fields (timestamp is illustrative and differs at execution):

```javascript
{
  productId: "P201",
  active: true,
  discountedPrice: 58500,
  lowestQuote: 60000,
  updatedAt: ISODate("2026-12-26T00:00:00.000Z")
}
```

## 11. Understand the update response

Example of a successful update that changes a matched document:

```javascript
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 1,
  upsertedCount: 0
}
```

| Property | Meaning |
|---|---|
| acknowledged | The write was acknowledged. This does not guarantee a document was changed. |
| matchedCount | Number of documents matched by the filter. |
| modifiedCount | Number of documents actually changed by the update. |
| insertedId | Identifier associated with an insert/upsert, where reported; null in these ordinary updates. |
| upsertedCount | Number of documents inserted through an upsert. |

| matchedCount | modifiedCount | Interpretation |
|---:|---:|---|
| 0 | 0 | Incorrect filter, collection, database or no matching document. |
| 1 | 0 | Matched, but there was no actual change (e.g., setting the same value or renaming an absent field). |
| 1 | 1 | A matching document was successfully changed. |

## 12. Shell history and reviewing commands

The history commands used in the session were:

```javascript
history
history()
```

Typing `history` without parentheses refers to the shell's history function; `history()` invokes it to display history in the shell version used in this session.

For Windows PowerShell, the saved history file can be inspected separately:

```powershell
Get-Content "$env:USERPROFILE\.mongodb\mongosh\mongosh_repl_history" -Tail 50
```

This returns the last 50 physical lines, not necessarily 50 unique queries. Multiline history entries and shell-specific serialization may make the output less readable. The saved history may contain other commands or data, so review it before sharing.

## 13. Operator reference — Day 2

| Operator or method | Category | Purpose |
|---|---|---|
| insertMany() | Create | Insert multiple documents. |
| countDocuments() | Read | Count documents matching a filter. |
| find() | Read | Retrieve matching documents as a cursor. |
| findOne() | Read | Retrieve one matching document, or null. |
| $not | Logical | Negate a field-level condition. |
| $nor | Logical | Match none of the listed conditions. |
| $gt | Comparison | Greater than. |
| $lt | Comparison | Less than. |
| $ne | Comparison | Not equal. |
| $type | Element | Match a BSON field type. |
| $exists | Element | Test field presence or absence. |
| $size | Array | Match an exact array length. |
| $mod | Evaluation | Match a division remainder. |
| $expr | Evaluation | Use aggregation expressions in a query. |
| $multiply | Arithmetic expression | Multiply numeric expressions. |
| updateOne() | Update | Modify at most one matching document. |
| $set | Update | Assign or create field values. |
| $mul | Update | Multiply a numeric field. |
| $rename | Update | Change a field name. |
| $currentDate | Update | Set a field to the current date or timestamp, depending on the specification. |

## 14. Quick revision and self-check

1. Why does searching for warrantyMonths: null return three products?
   - It includes explicit null and missing fields.
2. How can you identify missing warranty fields only?
   - Use `$exists: false`.
3. Which operator counts exactly three tags?
   - `$size: 3`.
4. Why does zero match even stock?
   - Zero divided by two has remainder zero.
5. How do you compare stock with a different field in each document?
   - Use `$expr` with field references.
6. What is the difference between $mul and $multiply?
   - `$mul` modifies a stored field; `$multiply` evaluates an arithmetic expression.
7. What does matchedCount: 0 indicate?
   - The filter did not match a document in the targeted collection.
8. Why did the rename fail in this lab?
   - It targeted products instead of products_day2.
9. Why was $currentDAte invalid?
   - MongoDB operator names are case-sensitive.
10. Does $rename change the field value?
    - No; it moves the existing value to the new field name.

---

**Training note:** All expected results are calculated from the six supplied sample documents and the sequence of updates above. They are not a live execution against your MongoDB instance. Query result ordering is not guaranteed without an explicit sort.

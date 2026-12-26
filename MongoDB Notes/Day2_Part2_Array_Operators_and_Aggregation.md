# MongoDB Day 2 — Part 2: Array Updates, Atomic Operations and Aggregation

**SmartCart inventory management | Hands-on training continuation**

Database: `test`  
Collection: `products_day2`  
Tool: MongoDB Shell (mongosh)

---

## 1. Business scenario and learning objectives

SmartCart already stores products, prices, stock, product tags, variants and customer reviews. The inventory team now needs to:

- Manage product tags without repeatedly adding duplicates.
- Insert, remove, sort and limit elements of embedded arrays.
- Combine incorrectly named review arrays and repair the document structure.
- Retrieve unique categories and brands.
- Decrease stock safely and immediately retrieve the updated quantity.
- Replace a complete document while preserving its identity.
- Build inventory reports using aggregation pipelines and calculated fields.
- Summarize products and inventory by category.

These notes continue the previous Day 2 dataset. The examples follow the supplied command history, with unsuccessful commands clearly distinguished from working commands.

## 2. Verify the starting data

```javascript
use test
db.products_day2.find()
db.products_day2.find({productId: "P201"})
```

**What is the use?** The first find retrieves all documents. The second uses an equality filter to retrieve the Lenovo ThinkPad product.

Relevant initial data (before this sequence of tag operations):

```javascript
{
  productId: "P201",
  name: "Lenovo ThinkPad",
  category: "Laptops",
  brand: "Lenovo",
  price: 65000,
  stock: 12,
  reorderLevel: 5,
  active: true,
  tags: ["business", "portable"],
  variants: [
    {color: "Black", stock: 7},
    {color: "Silver", stock: 5}
  ],
  discountedPrice: 58500
}
```

Other original products:

| Product ID | Name | Category | Brand | Price (₹) | Original stock | Active |
|---|---|---|---|---:|---:|---|
| P201 | Lenovo ThinkPad | Laptops | Lenovo | 65,000 | 12 | true |
| P202 | Dell Inspiron | Laptops | Dell | 55,000 | 3 | true |
| P203 | Samsung Galaxy | Mobiles | Samsung | 30,000 | 0 | false |
| P204 | Sony Headphones | Accessories | Sony | 9,000 | 18 | true |
| P205 | Apple iPhone | Mobiles | Apple | 80,000 | 10 | true |
| P206 | Logitech Mouse | Accessories | Logitech | 1,500 | 4 | true |

**Important:** The values and outputs in this document assume the initial dataset and each successful update is executed once in order (except the intentionally repeated $addToSet). If you have already completed the steps, verify the current state instead of blindly rerunning mutations.

For compact verification of tags:

```javascript
db.products_day2.findOne(
  {productId: "P201"},
  {_id: 0, productId: 1, tags: 1}
)
```

All the repeated full-product find commands from the history serve this same purpose: visually confirm each change before proceeding.

---

# Module 3 — Array update operators

## 3.1 $addToSet — Add a value only if it is not already present

### Definition and business use

`$addToSet` is an update operator that adds a value to an array only if that value is not already present. Use it for tags, assigned identifiers or categories where duplicate entries are undesirable.

### Previous state

```javascript
tags: ["business", "portable"]
```

### Execute

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {$addToSet: {tags: "Premium"}}
)
```

### How it works

1. The filter identifies product P201.
2. MongoDB checks whether the tags array contains the exact value "Premium".
3. If it is absent, the value is added; otherwise no change is made.

Expected array in the demonstrated order:

```javascript
tags: ["business", "portable", "Premium"]
```

Expected update counts: matchedCount = 1, modifiedCount = 1.

### Try the same command again

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {$addToSet: {tags: "Premium"}}
)
```

The exact value already exists. Expected matchedCount = 1, modifiedCount = 0.

```javascript
tags: ["business", "portable", "Premium"]
```

**Important:** $addToSet does not clean up duplicates that were already present, and it does not guarantee a particular array element order. The sequence below reflects the demonstrated array order. String matches in this example use the default case-sensitive comparison.

## 3.2 $addToSet with $each — Add multiple unique values

### Business requirement

Add both office and corporate tags without duplicating any existing tag.

### Execute

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {$addToSet: {tags: {$each: ["office", "corporate"]}}}
)
```

- $addToSet ensures each supplied value is added only if it is absent.
- $each tells MongoDB to process each value in the supplied array separately.

| Previous array | New array (demonstrated order) |
|---|---|
| business, portable, Premium | business, portable, Premium, office, corporate |

Without $each, an array passed to $addToSet is considered a single value, not a list of independent additions.

## 3.3 $pop — Remove the first or last element

`$pop` removes one element from an array by its position. The value -1 means first element; 1 means last element.

### Remove the first element

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {$pop: {tags: -1}}
)
```

Before: `["business", "portable", "Premium", "office", "corporate"]`

After: `["portable", "Premium", "office", "corporate"]`

### Remove the last element

The following attempt contained a misspelled method name:

```javascript
// Incorrect: updateOnd is not a collection method
db.products_day2.updateOnd(
  {productId: "P201"},
  {$pop: {tags: 1}}
)
```

Correct command:

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {$pop: {tags: 1}}
)
```

Before: `["portable", "Premium", "office", "corporate"]`

After: `["portable", "Premium", "office"]`

### Business applications

Remove the oldest item from a queue or the most recently appended item from a stack. $pop does not search for a particular value; it removes one element by its first/last position.

## 3.4 $pullAll — Remove all occurrences of specified values

### Business requirement

Remove the Premium and office tags because the product is no longer part of those classifications.

First attempt in the history:

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {$pullAll: {tags: ["premium", "office"]}}
)
```

Before: `["portable", "Premium", "office"]`

After: `["portable", "Premium"]`

Why is Premium still present? In this lab, "premium" and "Premium" are different strings. The office value matches and is removed.

Correct command:

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {$pullAll: {tags: ["Premium", "office"]}}
)
```

Before: `["portable", "Premium"]`

After: `["portable"]`

If office has already been removed, nothing further happens to it. $pullAll removes every occurrence of the specified matching values.

### Comparison

| Operator | Purpose |
|---|---|
| $pop | Remove one element from the first or last position. |
| $pullAll | Remove all occurrences of explicitly supplied values. |
| $pull | Remove array elements that satisfy a supplied value or condition. |

## 3.5 $push, $each and $position — Insert a tag at a specified index

### Business requirement

Show the featured tag first in the tag array.

Incorrect attempt:

```javascript
// Incorrect: a collection is not a callable method
db.products_day2(
  {productId: "P201"},
  {$push: {tags: {$each: ["featured"], $position: 0}}}
)
```

Correct command:

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {
    $push: {
      tags: {
        $each: ["featured"],
        $position: 0
      }
    }
  }
)
```

### How it works

- $push adds elements to an existing array; it normally appends them.
- $each specifies the elements to insert.
- $position: 0 places them at the start of the array. Array indexes start at zero.

Before: `["portable"]`

After: `["featured", "portable"]`

The final array agrees with the product state observed in your session.

### $push versus $addToSet

| Feature | $push | $addToSet |
|---|---|---|
| Allows duplicate values to be added | Yes | No, for a value already present |
| Add multiple independent elements using $each | Yes | Yes |
| Supports $position, $sort and $slice modifiers | Yes | No |
| Typical use | Ordered activity or event history | Unique tags or membership |

## 3.6 $sort and $slice — Keep only the latest reviews

### Business requirement

SmartCart wants three recent reviews embedded inside the product document, while keeping a separate full review history if required. This is a bounded-array example of the subset pattern.

### Step 1 — Understand the original mistake

The initial command created the following array:

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {
    $set: {
      recentViews: [
        {reviewId: 1, rating: 5, comment: "Excellent"},
        {reviewId: 2, rating: 4, comment: "Good"},
        {reviewId: 3, rating: 5, comment: "Recommended"}
      ]
    }
  }
)
```

The name was recentViews instead of recentReviews. $set creates a field if it does not exist or replaces its value if it does.

The next attempt also missed a comma between $each and $sort:

```javascript
// Incorrect syntax — do not run
db.products_day2.updateOne(
  {productId: "P201"},
  {$push: {recentReviews: {$each: [
    {reviewId: 4, rating: 4, comment: "Good Performance"}
  ] $sort: {reviewId: -1}, $slice: 3}}}
)
```

Correct syntax from the history:

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {
    $push: {
      recentReviews: {
        $each: [
          {reviewId: 4, rating: 4, comment: "Good Performance"}
        ],
        $sort: {reviewId: -1},
        $slice: 3
      }
    }
  }
)
```

However, the correct syntax still targeted a different field. MongoDB created recentReviews and added Review 4 there, while the first three reviews remained in recentViews.

Observed state:

```text
recentViews   [1] [2] [3]
recentReviews [4]
```

Verification:

```javascript
db.products_day2.find(
  {productId: "P201"},
  {_id: 0, recentReviews: 1}
)
```

Only Review 4 appeared, as expected from the actual fields.

### Step 2 — Repair the two arrays using an aggregation pipeline update

Use this step only when both source arrays exist and are in the split state above. Do not run it again on an already repaired document.

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  [
    {
      $set: {
        recentReviews: {
          $concatArrays: ["$recentViews", "$recentReviews"]
        }
      }
    },
    {$unset: "recentViews"}
  ]
)
```

**What is the use?** Consolidate information without retyping or losing existing reviews.

- The second argument is an array of aggregation stages, not a conventional update-operator object.
- $set is an aggregation stage here; it calculates a new field value.
- $concatArrays takes two array expressions and concatenates them.
- "$recentViews" and "$recentReviews" are references to existing fields.
- $unset is an aggregation stage here, removing the unwanted field.

After:

```javascript
recentReviews: [
  {reviewId: 1, rating: 5, comment: "Excellent"},
  {reviewId: 2, rating: 4, comment: "Good"},
  {reviewId: 3, rating: 5, comment: "Recommended"},
  {reviewId: 4, rating: 4, comment: "Good Performance"}
]
```

$concatArrays does not deduplicate. A missing/null input to this expression produces a null result, and a non-array input may error; therefore verify the split state before running this specific repair.

### Step 3 — Sort and slice without inserting Review 4 again

One attempt in the history accidentally recreated recentViews:

```javascript
// Valid syntax, wrong field for this requirement
db.products_day2.updateOne(
  {productId: "P201"},
  {$push: {recentViews: {$each: [], $sort: {reviewId: -1}, $slice: 3}}}
)
```

That change created an empty recentViews array in the observed document. It did not sort or trim recentReviews.

Correct command:

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {
    $push: {
      recentReviews: {
        $each: [],
        $sort: {reviewId: -1},
        $slice: 3
      }
    }
  }
)
```

### Processing stages

```text
Previous array       [1] [2] [3] [4]
$each: []            [1] [2] [3] [4]   (no new review)
$sort: reviewId -1    [4] [3] [2] [1]   (descending)
$slice: 3            [4] [3] [2]       (keep first three)
                                       Review 1 removed
```

MongoDB applies push modifiers by inserting elements, sorting, slicing, then storing the result. A positive slice retains the first N elements; a negative slice retains the last N elements. Sorting by descending reviewId is appropriate only if greater IDs correspond to newer reviews.

### Step 4 — Verify and clean up the accidental field

```javascript
db.products_day2.find(
  {productId: "P201"},
  {_id: 0, recentReviews: 1}
)
```

Expected array:

```javascript
recentReviews: [
  {reviewId: 4, rating: 4, comment: "Good Performance"},
  {reviewId: 3, rating: 5, comment: "Recommended"},
  {reviewId: 2, rating: 4, comment: "Good"}
]
```

Check the full document and, if recentViews is unwanted or empty, remove it:

```javascript
db.products_day2.find({productId: "P201"})
db.products_day2.updateOne(
  {productId: "P201"},
  {$unset: {recentViews: ""}}
)
db.products_day2.find({productId: "P201"})
```

Here $unset is a traditional update operator, and the assigned value is irrelevant. It removes the field if present.

### Step 5 — Clean implementation for a fresh practice document

The following is an optional alternative for a reset/new lab only. It overwrites the review array; do not run it if you want to preserve the completed session.

```javascript
db.products_day2.updateOne(
  {productId: "P201"},
  {$set: {recentReviews: [
    {reviewId: 1, rating: 5, comment: "Excellent"},
    {reviewId: 2, rating: 4, comment: "Good"},
    {reviewId: 3, rating: 5, comment: "Recommended"}
  ]}}
)

db.products_day2.updateOne(
  {productId: "P201"},
  {$push: {recentReviews: {
    $each: [{reviewId: 4, rating: 4, comment: "Good Performance"}],
    $sort: {reviewId: -1},
    $slice: 3
  }}}
)
```

Expected review IDs: [4, 3, 2].

**Production note:** Use createdAt for chronological sorting, with a unique tie-breaker if needed. Preserve full review history outside the limited array if the business requires it.

---

# Module 4 — Distinct values

## 4.1 distinct() — Retrieve unique categories

### Definition

distinct() is a collection method that returns an array of unique values for a specified field, optionally restricted by a query filter.

Incorrect field name from the history:

```javascript
db.products_day2.distinct("Category")
```

Expected: [] for this dataset, since the field is stored as lowercase category and no document has Category.

Correct command:

```javascript
db.products_day2.distinct("category")
```

Expected values (order not guaranteed):

```javascript
["Laptops", "Mobiles", "Accessories"]
```

### Business use

Populate the category dropdown in the e-commerce portal without displaying the same category multiple times.

## 4.2 distinct() with a filter — Brands of active products

```javascript
db.products_day2.distinct("brand", {active: true})
```

MongoDB first restricts eligible documents to active products, then retrieves distinct brand values.

Expected set of values:

```javascript
["Lenovo", "Dell", "Sony", "Apple", "Logitech"]
```

Samsung is excluded because P203 has active: false. Returned order is not guaranteed.

---

# Module 5 — Atomic find-and-modify methods

## 5.1 Verify the stock before ordering a product

```javascript
db.products_day2.findOne(
  {productId: "P202"},
  {_id: 0, productId: 1, stock: 1}
)
```

Expected:

```javascript
{productId: "P202", stock: 3}
```

The first object is the filter; the second is a projection. _id: 0 excludes the ID; productId: 1 and stock: 1 include those fields.

## 5.2 findOneAndUpdate() — Decrease stock and return updated value

### Business requirement

When a customer orders one Dell Inspiron, reduce its available stock by one, but do not sell when stock is zero.

Incorrect method name from the history:

```javascript
// Incorrect: lowercase u in update
db.products_day2.findOneAndupdate(
  {productId: "P202", stock: {$gte: 1}},
  {$inc: {stock: -1}},
  {returnDocument: "after", projection: {_id: 0, productId: 1, stock: 1}}
)
```

Correct command:

```javascript
db.products_day2.findOneAndUpdate(
  {productId: "P202", stock: {$gte: 1}},
  {$inc: {stock: -1}},
  {
    returnDocument: "after",
    projection: {_id: 0, productId: 1, stock: 1}
  }
)
```

### Parameter explanation

| Part | Purpose |
|---|---|
| productId: "P202" | Identifies Dell Inspiron. |
| $gte: 1 | Stock must be at least one. |
| $inc: {stock: -1} | Decreases stock by one. |
| returnDocument: "after" | Returns the updated document, rather than the prior state. |
| projection | Controls the returned fields, not the stored fields. |

### Previous state → operation → final state

```text
Stock = 3
    |
    | Filter verifies stock >= 1
    v
$inc: -1
    |
    v
Stock = 2
```

Observed output:

```javascript
{productId: "P202", stock: 2}
```

The filter and update are performed atomically on one document. If stock is already zero, the condition fails and the method returns null; no stock decrement occurs. This helps prevent overselling for this single stock counter. A real application may also need an order transaction, unique product IDs and retry/idempotency handling.

**Important:** Running the successful command again decreases stock again if stock is still positive.

## 5.3 findOneAndReplace() — Replace a document and return it

### Business requirement

Replace an outdated product configuration with a new authoritative snapshot.

Step 1: Insert the temporary product (only if not already present).

```javascript
db.products_day2.insertOne({
  productId: "TEMP101",
  name: "Ole Speaker",
  price: 2000,
  stock: 5,
  brand: "Demo",
  tags: ["audio"]
})
```

The name "Ole Speaker" is retained exactly from the shell history.

```javascript
db.products_day2.find({productId: "TEMP101"})
```

Previous state:

```javascript
{
  _id: ObjectId("6b2f68c23dddcb64e415db8a"),
  productId: "TEMP101",
  name: "Ole Speaker",
  price: 2000,
  stock: 5,
  brand: "Demo",
  tags: ["audio"]
}
```

The ObjectId shown is the one observed in the recorded session. A new insertion in a different lab creates a different ID.

### Step 2 — Understand the unsuccessful query

```javascript
// Incorrect arguments for the intended operation
db.products_day2.findOneAndReplace(
  {productId: "TEMP101", name: "New Speaker", price: 25000, stock: 10},
  {returnDocument: "after"}
)
```

The first object is interpreted as the filter; the second is interpreted as the replacement document, not options. No match was found because the existing document still has the old name, price and stock. It returned null in your session. If such a filter did match, the second argument would be a replacement containing returnDocument as a stored field, not a valid way of specifying options. Do not run this example.

### Step 3 — Correct the three arguments

```javascript
db.products_day2.findOneAndReplace(
  {productId: "TEMP101"},
  {
    productId: "TEMP101",
    name: "New Speaker",
    price: 25000,
    stock: 10
  },
  {returnDocument: "after"}
)
```

Notice the price is 25000, as in your actual successful shell command (not 2500 from an earlier illustrative tutorial).

Expected returned document:

```javascript
{
  _id: ObjectId("6b2f68c23dddcb64e415db8a"),
  productId: "TEMP101",
  name: "New Speaker",
  price: 25000,
  stock: 10
}
```

| Field | Before | After |
|---|---|---|
| _id | Original ObjectId | Preserved |
| productId | TEMP101 | TEMP101 |
| name | Ole Speaker | New Speaker |
| price | 2000 | 25000 |
| stock | 5 | 10 |
| brand | Demo | Removed |
| tags | ["audio"] | Removed |

All original fields omitted from the replacement are removed, except the existing _id is preserved when omitted. A replacement cannot change the immutable _id.

### Step 4 — Read the collection correctly

These attempted queries were invalid:

```javascript
// Incorrect: products_day2 is a collection, not a function
db.products_day2().find()
db.products_day2().find({})
```

Correct:

```javascript
db.products_day2.find()
```

or:

```javascript
db.products_day2.find({})
```

An empty filter retrieves every document.

### Comparison of methods

| Method | Behavior | Returns |
|---|---|---|
| updateOne() | Updates selected fields when using update operators | Acknowledgment and counts |
| findOneAndUpdate() | Updates one matching document | Prior or updated document |
| replaceOne() | Replaces one matching document | Acknowledgment and counts |
| findOneAndReplace() | Replaces one matching document | Prior or replacement document |
| findOneAndDelete() | Deletes one matching document | Deleted document or null |

The supplied history does not show a successful delete of TEMP101. Keep it until completing the aggregation report examples, unless you deliberately want to exclude the temporary document.

---

# Module 6 — Aggregation framework

## 6.1 Definition and processing model

An aggregation pipeline processes input documents through a sequence of stages. Each stage receives the output of the previous stage and transforms, filters, groups or sorts that output.

General syntax:

```javascript
db.collection.aggregate([
  {$match: {/* filter */}},
  {$project: {/* output fields and expressions */}},
  {$group: {/* group and accumulators */}},
  {$sort: {/* sort keys */}}
])
```

Each stage must be enclosed in braces. Not every pipeline needs every stage.

```text
Collection documents
        |
        v
$match    -- select matching documents
        |
        v
$project  -- shape fields and calculate values
        |
        v
$group    -- combine documents into groups, if required
        |
        v
$sort     -- order resulting documents, if required
```

The pipelines used below only read and calculate results. They do not persist changes to original documents. Aggregation pipelines can write results when using special stages such as $merge or $out, but neither is used here.

## 6.2 $match — Filter active products in stock

```javascript
db.products_day2.aggregate([
  {$match: {active: true, stock: {$gt: 0}}}
])
```

### How it works

- $match filters incoming documents.
- active: true checks that the product is enabled.
- $gt: 0 checks that stock is greater than zero.
- Both conditions must match (implicit AND).

Expected product IDs: P201, P202, P204, P205, P206.

P203 is inactive and has no stock. TEMP101, if it remains, has no active field after replacement and does not satisfy active: true.

## 6.3 $project and $multiply — Calculate inventory value

### Business requirement

Produce an inventory valuation report for active products with available stock.

```javascript
db.products_day2.aggregate([
  {$match: {active: true, stock: {$gt: 0}}},
  {
    $project: {
      _id: 0,
      productId: 1,
      name: 1,
      price: 1,
      stock: 1,
      inventoryValue: {$multiply: ["$price", "$stock"]}
    }
  }
])
```

### Operator explanation

| Expression | Meaning |
|---|---|
| $match | Selects saleable products. |
| $project | Selects fields and calculates new output fields. |
| _id: 0 | Excludes the original document ID. |
| productId: 1, name: 1, price: 1, stock: 1 | Retain the selected fields. |
| "$price", "$stock" | Field references within the current input document. |
| $multiply | Multiplies the two expression values. |

Formula: inventoryValue = unit price × stock.

### Expected output

Based on the original dataset and the P202 stock decrement from 3 to 2:

| Product ID | Name | Price (₹) | Stock | Inventory value (₹) |
|---|---|---:|---:|---:|
| P201 | Lenovo ThinkPad | 65,000 | 12 | 7,80,000 |
| P202 | Dell Inspiron | 55,000 | 2 | 1,10,000 |
| P204 | Sony Headphones | 9,000 | 18 | 1,62,000 |
| P205 | Apple iPhone | 80,000 | 10 | 8,00,000 |
| P206 | Logitech Mouse | 1,500 | 4 | 6,000 |

There is no $sort in this pipeline, so the order of actual output documents is not guaranteed.

Example output document:

```javascript
{
  productId: "P201",
  name: "Lenovo ThinkPad",
  price: 65000,
  stock: 12,
  inventoryValue: 780000
}
```

The original product document is not updated with inventoryValue.

## 6.4 Arithmetic aggregation expressions — Price and packaging calculations

### Business requirements

For P201, display the original price, an illustrative 18% additional charge, final price, a separately calculated ₹5,000 discount, units left over after packing full boxes, and the total number of boxes needed.

### Incorrect query in history

The key mistake was a missing opening stage brace:

```javascript
// Incorrect
db.products_day2.aggregate([$match: {productId: "P201"}},
  /* remaining stages */
])
```

Change aggregate([$match:... to aggregate([{$match:...

The field name dicountedPrice was also misspelled; that typo would create a wrongly named output field but is not itself a syntax error.

### Correct command

```javascript
db.products_day2.aggregate([
  {$match: {productId: "P201"}},
  {
    $project: {
      _id: 0,
      name: 1,
      originalPrice: "$price",
      additionalCharge: {$multiply: ["$price", 0.18]},
      finalPrice: {
        $add: ["$price", {$multiply: ["$price", 0.18]}]
      },
      discountedPrice: {$subtract: ["$price", 5000]},
      remainingUnits: {$mod: ["$stock", 5]},
      boxesRequired: {$ceil: {$divide: ["$stock", 5]}}
    }
  }
])
```

### Expression reference

| Expression | Definition | P201 calculation | Result |
|---|---|---|---:|
| originalPrice: "$price" | Create an output alias for a field value | 65000 | 65000 |
| $multiply | Multiply numeric operands | 65000 × 0.18 | 11700 |
| $add | Add numeric operands | 65000 + 11700 | 76700 |
| $subtract | Subtract second operand from first | 65000 − 5000 | 60000 |
| $mod | Return the remainder of division | 12 mod 5 | 2 |
| $divide | Divide first operand by second | 12 / 5 | 2.4 |
| $ceil | Return smallest integer greater than or equal to a number | ceil(2.4) | 3 |

### Packaging illustration

```text
12 laptops; capacity = 5 laptops per box

Box 1              Box 2              Box 3
[1][2][3][4][5]    [6][7][8][9][10]   [11][12][ ][ ][ ]

Full boxes: 2
Leftover units: 2
Required boxes: 3
```

### Expected output

```javascript
[
  {
    name: "Lenovo ThinkPad",
    originalPrice: 65000,
    additionalCharge: 11700,
    finalPrice: 76700,
    discountedPrice: 60000,
    remainingUnits: 2,
    boxesRequired: 3
  }
]
```

The illustrative charge and fixed discount are independent calculations based on the original price; they are not combined into a single pricing rule.

Verify that stored values are unchanged:

```javascript
db.products_day2.findOne(
  {productId: "P201"},
  {_id: 0, price: 1, discountedPrice: 1, stock: 1}
)
```

Expected stored price = 65000; stored discountedPrice = 58500; stock = 12. The projected discountedPrice of 60000 is only a calculated report value.

### Update versus aggregation expressions

| Update operator | Aggregation expression | Difference |
|---|---|---|
| $mul | $multiply | $mul changes a stored field; $multiply calculates a value. |
| $inc | $add / $subtract | $inc updates a numeric field; $add and $subtract compute expression values. |
| Query $mod | Aggregation $mod | Query $mod matches by divisor/remainder; aggregation $mod returns the remainder. |
| Update $set | Aggregation $set | Update $set assigns field values; aggregation $set evaluates expressions within a pipeline. |

## 6.5 $group and accumulators — Category-wise inventory summary

### Business requirement

Management wants the number of products, total quantity of stock, average unit price, cheapest unit price and most expensive unit price for every category.

### Execute the query from your history

```javascript
db.products_day2.aggregate([
  {
    $group: {
      _id: "$category",
      totalProducts: {$sum: 1},
      totalStock: {$sum: "$stock"},
      averagePrice: {$avg: "$price"},
      minimumPrice: {$min: "$price"},
      maximumPrice: {$max: "$price"}
    }
  },
  {$sort: {_id: 1}}
])
```

### What is $group?

$group combines input documents sharing a grouping key. It produces one output document per unique group, with values computed by accumulator expressions.

Here the output _id is the category name, not the original product ObjectId.

### Accumulator definition

| Field | Accumulator | What it calculates |
|---|---|---|
| _id | "$category" | Grouping key, category. |
| totalProducts | $sum: 1 | Add one for each input product document. |
| totalStock | $sum: "$stock" | Sum available units in the category. |
| averagePrice | $avg: "$price" | Mean of numerical product prices (not stock-weighted). |
| minimumPrice | $min: "$price" | Lowest price in the group. |
| maximumPrice | $max: "$price" | Highest price in the group. |
| $sort: {_id: 1} | Pipeline stage | Sort output groups by category ascending. |

### How MongoDB groups the input documents

```text
Laptops       P201: 65,000 / 12 units
              P202: 55,000 /  2 units
                         |
                         +--> 2 products, stock 14, avg 60,000

Mobiles       P203: 30,000 /  0 units
              P205: 80,000 / 10 units
                         |
                         +--> 2 products, stock 10, avg 55,000

Accessories   P204:  9,000 / 18 units
              P206:  1,500 /  4 units
                         |
                         +--> 2 products, stock 22, avg 5,250
```

### Expected category summary based on the original six products

| Category | Total products | Total stock | Average price (₹) | Minimum (₹) | Maximum (₹) |
|---|---:|---:|---:|---:|---:|
| Accessories | 2 | 22 | 5,250 | 1,500 | 9,000 |
| Laptops | 2 | 14 | 60,000 | 55,000 | 65,000 |
| Mobiles | 2 | 10 | 55,000 | 30,000 | 80,000 |

The Mobiles group includes the inactive Samsung product because no $match stage filters active products in this pipeline.

### Important: Why an extra group with _id: null may appear

The temporary product TEMP101 was replaced with price 25000 and stock 10, but the replacement document has no category field. If TEMP101 still exists (as indicated by the supplied command history), it joins the missing/null category group:

```javascript
{
  _id: null,
  totalProducts: 1,
  totalStock: 10,
  averagePrice: 25000,
  minimumPrice: 25000,
  maximumPrice: 25000
}
```

With ordinary ascending BSON sort order, the null group appears before the named category groups. If TEMP101 has been deleted, the extra group will not appear. Additional uncategorized documents would change the group's figures.

### Optional business improvement: exclude uncategorized products

This is an additional query, not a command claimed to have been in your history.

```javascript
db.products_day2.aggregate([
  {$match: {category: {$type: "string"}}},
  {
    $group: {
      _id: "$category",
      totalProducts: {$sum: 1},
      totalStock: {$sum: "$stock"},
      averagePrice: {$avg: "$price"},
      minimumPrice: {$min: "$price"},
      maximumPrice: {$max: "$price"}
    }
  },
  {$sort: {_id: 1}}
])
```

For this dataset with scalar category values, this filter excludes null and missing categories, without deleting any product. If only active products should count, also add active: true to that $match filter. That changes the business scope and excludes P203.

### Optional lab cleanup after reporting

If TEMP101 was created solely for this exercise and is no longer needed:

```javascript
db.products_day2.findOne({productId: "TEMP101"})
db.products_day2.findOneAndDelete({productId: "TEMP101"})
db.products_day2.findOne({productId: "TEMP101"})
```

The final findOne should return null (assuming only one temporary product existed). Do not delete real products during practice.

## 6.6 $sort: Two different contexts

| Context | Example | What is sorted? |
|---|---|---|
| $push update modifier | $push: {recentReviews: {$each: [], $sort: {reviewId: -1}}} | Elements inside one product's array. |
| Aggregation pipeline stage | {$sort: {_id: 1}} | Output documents in the pipeline. |

1 means ascending and -1 means descending in these sort specifications.

---

# Module 7 — Error diagnosis checklist

| Original error or unexpected result | Reason | Correction |
|---|---|---|
| updateOnd() | Misspelled method | updateOne() |
| $pullAll with "premium" left "Premium" | Strings differ in case under default comparison | Use "Premium" |
| db.products_day2(...) | Collection used as a function | db.products_day2.updateOne(...) |
| Missing comma before $sort | Invalid JavaScript object syntax | Add comma after the $each array |
| recentViews vs recentReviews | Two different fields | Merge existing arrays once, then use recentReviews |
| distinct("Category") | Case mismatch in field name | distinct("category") |
| findOneAndupdate() | Wrong capitalization of method | findOneAndUpdate() |
| findOneAndReplace(filter plus new values, options) | Replacement data was included in filter; options became the replacement argument | Separate filter, replacement and options |
| db.products_day2().find() | Collection name followed by () | db.products_day2.find() |
| aggregate([$match: ... | Missing opening stage brace | aggregate([{$match: ... |
| dicountedPrice | Misspelled output alias | discountedPrice |
| Group _id: null | Missing category in extra product | Filter uncategorized records if required |

### Interpret update responses

| matchedCount | modifiedCount | Interpretation |
|---:|---:|---|
| 0 | 0 | No document matched the filter. |
| 1 | 0 | Document matched, but no value changed (e.g., duplicate $addToSet). |
| 1 | 1 | A document changed. Verify the intended field; a typo can create a different field. |

findOneAndUpdate(), findOneAndReplace() and findOneAndDelete() are different: in mongosh they return a document or null instead of the standard update-count response.

---

# Module 8 — Complete operator reference

| Operator or method | Type | Purpose |
|---|---|---|
| find() | Read method | Retrieve matching documents as a cursor. |
| findOne() | Read method | Retrieve one document or null. |
| updateOne() | Update method | Modify at most one matched document. |
| insertOne() | Insert method | Insert one document. |
| $addToSet | Array update | Add a value if it is not already present. |
| $each | Array update modifier | Supply multiple values separately. |
| $pop | Array update | Remove first or last element. |
| $pullAll | Array update | Remove all occurrences of supplied values. |
| $push | Array update | Insert elements into an array. |
| $position | $push modifier | Specify insertion index. |
| $sort | $push modifier | Sort array elements. |
| $slice | $push modifier | Limit retained array elements. |
| $set | Update / pipeline stage | Assign field values or produce computed fields. |
| $unset | Update / pipeline stage | Remove fields. |
| $concatArrays | Aggregation expression | Combine arrays. |
| distinct() | Read method | Return unique field values. |
| $gte | Query comparison | Greater than or equal to. |
| $gt | Query comparison | Greater than. |
| $inc | Numeric update | Increment or decrement a numeric field. |
| findOneAndUpdate() | Atomic single-document method | Update and return a document. |
| findOneAndReplace() | Atomic single-document method | Replace and return a document. |
| findOneAndDelete() | Atomic single-document method | Delete and return a document. |
| aggregate() | Aggregation method | Execute a pipeline. |
| $match | Pipeline stage | Filter documents. |
| $project | Pipeline stage | Reshape output and calculate fields. |
| $multiply | Arithmetic expression | Multiply values. |
| $add | Arithmetic expression | Add values. |
| $subtract | Arithmetic expression | Subtract values. |
| $mod | Arithmetic expression | Return remainder. |
| $divide | Arithmetic expression | Divide numeric operands. |
| $ceil | Arithmetic expression | Round up to the next integer when needed. |
| $group | Pipeline stage | Summarize documents by key. |
| $sum | Accumulator | Count documents or sum numeric values. |
| $avg | Accumulator | Calculate arithmetic mean. |
| $min | Accumulator | Return minimum value. |
| $max | Accumulator | Return maximum value. |
| $sort | Pipeline stage | Sort result documents. |

## 9. Revision questions with answers

1. **Why does adding Premium twice using $addToSet modify the document only once?**  
   The second call finds that the exact value is already present.

2. **What does $each do?**  
   It lets $push or $addToSet process the supplied array elements as separate values.

3. **What is the difference between $pop: -1 and $pop: 1?**  
   -1 removes the first element and 1 removes the last element.

4. **Why did $pullAll with premium not remove Premium?**  
   With the default case-sensitive comparison, the two values are different strings.

5. **What does $position: 0 do?**  
   It inserts the new elements at the beginning of the array.

6. **How do you keep only the latest three reviews?**  
   Use $push with $each, descending $sort and positive $slice: 3; use a timestamp in real chronological data.

7. **Why did MongoDB create recentViews and recentReviews?**  
   Different field names are treated separately. A permitted update may create an absent field.

8. **Why use distinct() instead of find() for a category dropdown?**  
   distinct returns unique field values rather than complete matching documents.

9. **How does the P202 stock update prevent decrementing zero stock?**  
   The stock >= 1 condition is part of the same atomic single-document update.

10. **Why did the first findOneAndReplace() return null?**  
    The new name, price and stock were incorrectly included in the filter and did not match the old document.

11. **Why are brand and tags removed by a replacement?**  
    A complete replacement discards omitted fields except for the preserved immutable _id.

12. **What is the difference between $match and $project?**  
    $match selects documents; $project selects, reshapes and calculates output fields.

13. **Why does $ceil: 2.4 result in three boxes?**  
    It rounds up to the integer capacity needed for all twelve units.

14. **What does $sum: 1 mean inside $group?**  
    Count one for each document in the group.

15. **What is the difference between $min and $max?**  
    $min finds the lowest value; $max finds the highest.

16. **Why can _id: null appear in the category report?**  
    An input document can have a missing or null category, such as the temporary replaced speaker.

17. **Does the $project calculation change the original product price?**  
    No. This read-only pipeline returns the computed value without storing it.

---

**Execution and verification note:** These notes reconstruct and explain all distinct commands and errors in the supplied history. Repeated find commands are consolidated into verification steps. Expected outputs are derived from the supplied product data and observed updates, not executed against your local MongoDB server. Repeated updates, duplicate IDs or other data changes can alter the actual results.

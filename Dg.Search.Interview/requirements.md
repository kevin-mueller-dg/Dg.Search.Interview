### Build a Search _(with filters)_
Your goal is to implement a simple search endpoint, which allows finding a product via a user query.
Additionally, the endpoint should return filters and accept a set of filter inputs, to narrow down the search further.


### Detailed Requirements

#### Search Endpoint
`SearchController.cs` contains an HTTP endpoint with search & filtering functionality.

**Input:**
   1. a query string
   2. a list of filter selections

**Output:**
   1. a list of matching product names
   2. a list of filters with options and counts
      1. this list should only contain filters for which there are matching products


#### Data Structure
The `Data` folder contains a `products.json` file with product data.

Your search should run on SQL. There is already a barebone `SearchDbContext.cs`, alongside a sqlite connector (using EF Core) configured.

1. Extend SearchDbContext.cs with what you think makes the most sense to make the search and filters work.
2. Import the data from the `products.json` into the database.

If we don't have enough time, simply describe how you would implement the schema, and we will use a pre-built schema.

#### About the Data
- Every product has a unique id
- Every property has a unique id (meaning, the property `Display Size` will always have the id `2`)
- The property value is **not** unique. It is only unique in combination with its parent **property id**

#### Bonus Points
_(there aren't any points actually, don't worry)_

- The search is _fuzzy_ (partial matches, case-insensitive, ...)
- Products can be found via their brand name
- It is possible to filter by brand


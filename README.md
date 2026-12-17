# Fusion: Non-nullable field returns `null` without error when no direct `@lookup` exists for the type

**Product:** Hot Chocolate (Fusion)

**Version:** 16.8.2 (.NET 11, Aspire 17.0.1)

### Setup

- `src/Products`: owns a single `Product` (`id = 1`, `name = "Table"`) and exposes it via Relay `node(id: ID!): Node @lookup` (`AddGlobalObjectIdentification(o => o.MarkNodeFieldAsLookup = true)`).
- `src/Reviews`: exposes two `Review` items, each referencing a `Product` — review `1` references the existing product (`1`), and review `2` references a non-existent product (`2`). It also defines an `@internal` `@lookup` field `productById` on `Query` that is never used in execution.
- `src/Gateway`: Hot Chocolate Fusion gateway composed over `products` and `reviews`.

### Steps to reproduce

1. Run `dotnet run --project src/AppHost` to start the gateway and the two subgraphs.
2. Open the GraphQL IDE of the gateway at http://localhost:5100/graphql.
3. Run the operation
   ```graphql
   query MissingProduct {
     reviewWithMissingProduct {
       id
       text
       product {
         id
         name
       }
     }
   }
```
   - **With `GetProductById` in `src/Reviews/Types.cs`**: the gateway returns a `HC0018` error (`Cannot return null for non-nullable field.`) at `["reviews", 1, "product", "name"]` and propagates the null as expected (`"data": null`).
4. Comment out `GetProductById` in `src/Reviews/Types.cs`, restart the AppHost, and run `operations/reviews.graphql` again.
   - **Without `GetProductById`**: the gateway runs the exact same subgraph queries, but returns `"name": null` for the missing product with **no errors** in the response.

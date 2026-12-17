# Fusion: Missing error if non-nullable field returns `null` when no direct `@lookup` exists for the type

**Product:** Hot Chocolate (Fusion)

**Version:** 16.8.2 (.NET 11, Aspire 17.0.1)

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

### What is expected?

Since the product on the review cannot be resolved by the products subgraph (returns `null`) and the `product` field is non-nullable,
the response would violate the schema. With `o.DefaultErrorHandlingMode = ErrorHandlingMode.Null`, the gateway should null the affected
field that can't be resolved and add an error to `errors` with the path to it.

```json
{
  "errors": [
    {
      "message": "Cannot return null for non-nullable field.",
      "path": [
        "reviewWithMissingProduct",
        "product",
        "name"
      ],
      "extensions": {
        "code": "HC0018"
      }
    }
  ],
  "data": {
    "reviewWithMissingProduct": {
      "id": "UmV2aWV3OjI=",
      "text": "Missing product!",
      "product": {
        "id": "UHJvZHVjdDoy",
        "name": null
      }
    }
  }
}
```

### What is actually happening?

There is no error on the response.

```json
{
  "data": {
    "reviewWithMissingProduct": {
      "id": "UmV2aWV3OjI=",
      "text": "Missing product!",
      "product": {
        "id": "UHJvZHVjdDoy",
        "name": null
      }
    }
  }
}
```

However, providing an otherwise unused lookup for `Product` by uncommenting `src/Products/Types.cs:26-27`
changes the behavior and the error shows up as expected.

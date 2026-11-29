# Smart Product Catalog walkthrough

## Screens and request flow

1. **Login**: `AccountController.Login` validates `LoginViewModel`, creates the cookie, and redirects to `ProductsController.Index`. There is no database user table in this POC; the demo credentials come from configuration.
2. **Product list**: `ProductsController.Index` calls `ProductService.GetPagedAsync`, which calls `ProductRepository.GetPagedAsync` and `GetCategoriesAsync`; EF Core reads `Products` from SQL Server.
3. **Create/edit/delete**: the CRUD actions bind `ProductInputModel`, validate annotations, and call the matching `ProductService` method. The service maps to `Product`, generates an embedding on create/update, and the repository saves it through `AppDbContext`.
4. **Product details**: `ProductsController.Details` calls `ProductService.GetRequiredAsync`, then `ProductRepository.GetByIdAsync` loads the record.
5. **AI search**: `AISearchController.Index` sends the query to `GeminiEmbeddingService`, loads all products through `ProductService.GetAllAsync`, deserializes each `Embedding`, calls `VectorMath.CosineSimilarity`, sorts, and returns five `ProductSearchResult` values to `Views/AISearch/Index.cshtml`.

## Useful breakpoints

- `Program.cs`: `AddDbContext`, service registrations, startup `DbInitializer.SeedAsync`, and middleware order.
- `Data/DbInitializer.cs`: the `AddRange` call and `SaveChangesAsync`.
- `Controllers/AccountController.cs`: credential comparison and `SignInAsync`.
- `Controllers/ProductsController.cs`: each action entry point.
- `Services/ProductService.cs`: `GetPagedAsync`, `CreateAsync`, `UpdateAsync`, and `GenerateEmbeddingsAsync`.
- `Repositories/ProductRepository.cs`: `GetPagedAsync`, `GetByIdAsync`, and `SaveChangesAsync`.
- `Services/GeminiEmbeddingService.cs`: request URL/payload and JSON response parsing. Do not log the API key.
- `Controllers/AISearchController.cs`: `EmbedAsync`, product loop, score calculation, and `Take(5)`.
- `Services/VectorMath.cs`: `CosineSimilarity` for the dot product and vector lengths.
- `Views/AISearch/Index.cshtml`: rendering the score and product link.
- `Middleware/ExceptionHandlingMiddleware.cs`: `ProductNotFoundException` and unexpected exception branches.

## Run and configure

1. Confirm SQL Server LocalDB is installed.
2. From the repository root, run `dotnet build`.
3. Apply migrations if needed:
   `dotnet ef database update --project .\SmartProductCatelog\SmartProductCatelog.csproj --startup-project .\SmartProductCatelog\SmartProductCatelog.csproj`
4. Set the Gemini key in user-secrets (never commit it):
   `dotnet user-secrets init --project .\SmartProductCatelog\SmartProductCatelog.csproj`
   `dotnet user-secrets set "Gemini:ApiKey" "YOUR_KEY" --project .\SmartProductCatelog\SmartProductCatelog.csproj`
5. Run with `dotnet run --project .\SmartProductCatelog\SmartProductCatelog.csproj`.
6. Log in with `demo` / `ChangeMe!123`, or change `DemoUser` in local configuration.
7. Use **Generate embeddings** once after seeding. This requires the Gemini key and creates the vectors used by AI search.

The configured Gemini model is `gemini-embedding-001`. Verify the model name and API request shape against the Gemini documentation when deploying, because provider APIs can change.

## Ten interview questions

1. **Why use a repository?** It isolates EF Core query/persistence details from application behavior and makes the service easier to test.
2. **Why use a service?** It owns use-case logic such as validation flow, mapping, and embedding generation.
3. **Why not bind `Product` directly?** A view model limits fields exposed to HTTP and carries input validation rules.
4. **How does pagination work?** The repository uses `CountAsync`, `Skip`, and `Take` with a stable name ordering.
5. **Why use `AsNoTracking` for lists?** Read-only list queries do not need change tracking and use less memory.
6. **What does cosine similarity measure?** The angle between vectors; it compares direction while largely ignoring vector magnitude.
7. **Why generate embeddings outside SQL Server?** The external model creates the vector; SQL Server stores the JSON for this intentionally simple POC.
8. **How is the API key protected?** It is read from configuration/user-secrets and is not stored in source code.
9. **Why use cookie authentication here?** It is sufficient for a small server-rendered MVC POC without introducing a full identity schema.
10. **How would you productionize search?** Use a vector-capable search/database service, batch and cache embeddings, add retries/timeouts, and avoid loading every vector into application memory.

# Retail Sales REST API

A small ASP.NET Core REST API for managing retail sales data. It uses the existing Entity Framework Core data layer and SQL Server database.

## What it includes

- CRUD endpoints for products, customers, employees, orders, order items, and payments.
- Entity-specific searches such as products by category and orders by status.
- A shared repository for the CRUD operations that are the same for each entity. Each entity repository holds its own additional database queries.
- OpenAPI documentation and the Scalar API reference in Development mode.
- Centralized exception handling that returns Problem Details responses.

## Projects and request flow

```text
RetailSalesAPI
  Controllers -> Services -> Repository interfaces and repositories
                                      -> RetailSalesContext -> SQL Server

RetailSalesEFCore
  Models, database context, repositories, services, and EF Core migrations
```

The API project references `RetailSalesEFCore`. The console program in `RetailSalesEFCore` is a separate sample program; running the API does not run the console CRUD example.

## Requirements and database setup

- .NET 10 SDK
- SQL Server
- The Retail Sales database tables used by this project

Set the `RetailSalesConnection` value in `RetailSalesAPI/appsettings.json` to your SQL Server and database. Do not commit passwords or other private connection details to source control.

The current `InitialBaseline` migration has empty `Up` and `Down` methods; it assumes the database schema already exists. `AddSeedData` inserts the sample records. Create or restore the six tables before running the API if they are not already present.

The models use caller-supplied integer IDs. When creating a record, include its ID. Foreign-key values such as `CustomerId`, `EmployeeId`, `OrderId`, and `ProductId` must refer to records that already exist.

## Run the API

From this folder, run:

```powershell
dotnet run --project RetailSalesAPI/RetailSalesAPI.csproj
```

The Development launch profile opens the Scalar reference. It is available at:

- Scalar: `http://localhost:5141/scalar/v1`
- OpenAPI JSON: `http://localhost:5141/openapi/v1.json`

You can also use the read-only sample requests in `RetailSalesAPI/RetailSalesAPI.http`.

## API routes

Each resource supports the common CRUD routes below. `{id}` is that record's integer ID.

| HTTP method | Route | Purpose |
| --- | --- | --- |
| GET | `/api/{resource}` | Get all records |
| GET | `/api/{resource}/{id}` | Get one record |
| POST | `/api/{resource}` | Create a record |
| PUT | `/api/{resource}/{id}` | Replace a record |
| DELETE | `/api/{resource}/{id}` | Delete a record |

Use these resource names and additional searches:

| Resource | Additional route | Purpose |
| --- | --- | --- |
| `products` | `/api/products/by-category/{category}` | Find products in a category |
| `customers` | `/api/customers/by-city/{city}` | Find customers in a city |
| `customers` | `/api/customers/sorted-by-name` | List customers by name |
| `employees` | `/api/employees/by-job-title/{jobTitle}` | Find employees by job title |
| `orders` | `/api/orders/by-status/{status}` | Find orders by status |
| `orderitems` | `/api/orderitems/by-order/{orderId}` | Find the items for an order |
| `payments` | `/api/payments/by-order/{orderId}` | Find payments for an order |

For example, `GET /api/products/by-category/Electronics` returns products whose category is `Electronics`.

### Example create request

`POST /api/products` accepts the product fields from `CreateProductDto`:

```json
{
  "productId": 215,
  "productName": "Test Product",
  "category": "Electronics",
  "unitPrice": 1000,
  "stockQuantity": 20
}
```

For `PUT`, the ID in the URL must match the ID in the request body. A missing record returns `404 Not Found`; a mismatched ID returns `400 Bad Request`.

## Error handling

`AddProblemDetails()` and `UseExceptionHandler()` are configured centrally in the API startup. Unhandled exceptions are returned in a standard Problem Details response. `GET /api/products/test-error` deliberately throws an exception to demonstrate this behavior.

## Resume bullets

Use or adapt these bullets to describe the work accurately:

- Built an ASP.NET Core REST API with CRUD endpoints for six retail entities using Entity Framework Core and SQL Server.
- Organized data access with shared repository CRUD operations and entity-specific queries for products, customers, employees, orders, order items, and payments.
- Added OpenAPI and Scalar API documentation and centralized exception handling with Problem Details responses.

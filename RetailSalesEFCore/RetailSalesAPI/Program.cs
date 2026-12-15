
using Microsoft.EntityFrameworkCore;
using RetailSalesEFCore.Data;
using RetailSalesEFCore.Repositories;
using RetailSalesEFCore.Repositories.Interfaces;
using RetailSalesEFCore.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args); // Create the web application builder

// Database connection
var connectionString = builder.Configuration
    .GetConnectionString("RetailSalesConnection");

builder.Services.AddDbContext<RetailSalesContext>(
    options => options.UseSqlServer(connectionString));

// Dependency Injection
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<OrderItemService>();
builder.Services.AddScoped<PaymentService>();

// Controllers and API documentation
builder.Services.AddControllers(); // Enables your controller classes. 
builder.Services.AddOpenApi(); // Enables OpenApi (swagger) for API documentation and testing.

// Centralized error handling
//Add Problem Details basically provides a standardized way to represent errors in HTTP APIs. 
//For example, you forgot to add name in the request body, the API can return a response like this: 
// response: { "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1", "title": "One or more validation errors occurred.", "status": 400, "traceId": "|f3e8c4d0-4e7b2a9f3c2b4e7b.", "errors": { "Name": [ "The Name field is required." ] } }
//without AddProblemDetails(), the API would return a response like this:
// response: { "errors": { "Name": [ "The Name field is required." ] } }
//this is simpler because it provides a standardized format for error responses, making it easier for clients to understand and handle errors consistently across different endpoints. It also includes additional information like the trace ID, which can be useful for debugging and tracing issues in distributed systems.
builder.Services.AddProblemDetails();


// build the application
var app = builder.Build();

// OpenAPI and Scalar
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Enables OpenAPI (swagger) for API documentation and testing in development environment
    app.MapScalarApiReference(); // Enables Scalar API reference for API documentation and testing in development environment
}

// Global exception handling
app.UseExceptionHandler(); 

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

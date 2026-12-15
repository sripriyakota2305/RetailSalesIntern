//In Program.cs, were performing CRUD operations using Entity Framework Core in a console application. The code sets up the necessary services, repositories, and models to interact with a SQL Server database.
//It demonstrates how to create, read, update, and delete records for customers, employees, products, orders, order items, and payments.
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RetailSalesEFCore.Data;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Services;
using RetailSalesEFCore.Repositories;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore;

class Program
{
    static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
        // Get the connection string from configuration
        //var configuration is new ConfigurationBuilder()
        //ConfigurationBuilder is a class in Microsoft.Extensions.Configuration namespace that is used to build application configuration settings.
        //SetBasePath(Directory.GetCurrentDirectory()) sets the base path for the configuration files to the current directory of the application.
        //AddJsonFile("appsettings.json") adds the appsettings.json file to the configuration sources.
        //Build() builds the configuration and returns an IConfigurationRoot object that can be used to access the configuration settings.



        var connectionString =
            configuration.GetConnectionString("RetailSalesConnection");

        //Were getting the connection string from the configuration using the GetConnectionString method. The connection string is used to connect to the database.
        //RetailSalesConnection is the name of the connection string defined in the appsettings.json file. The connection string contains the information required to establish a connection to the database, such as the server name, database name, user credentials, etc.


        var services = new ServiceCollection();
        //ServiceCollection is a class in Microsoft.Extensions.DependencyInjection namespace
        //that is used to register services and their dependencies for dependency injection.

        services.AddDbContext<RetailSalesContext>( //AddDbContext is an extension method that registers the RetailSalesContext as a service in the dependency injection container.
            options => options.UseSqlServer(connectionString));

        // Repository registrations
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderItemRepository, OrderItemRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        //AddScoped is a method that registers a service with a scoped lifetime. A scoped service is created once per request within the scope.
        //In this case, we are registering the repository interfaces and their corresponding implementations.
        //This allows the services to be injected into the classes that require them, enabling loose coupling and easier testing.
        //The repository pattern is used to abstract the data access logic from the business logic, providing a cleaner and more maintainable codebase.
        //scoped lifetime means that a new instance of the service will be created for each HTTP request, and it will be shared within that request.
        //This is suitable for services that interact with the database context, as it ensures that the same context instance is used throughout the request.

        // Service registrations
        services.AddScoped<CustomerService>();
        services.AddScoped<ProductService>();
        services.AddScoped<EmployeeService>();
        services.AddScoped<OrderService>();
        services.AddScoped<OrderItemService>();
        services.AddScoped<PaymentService>();
        //Here, we are registering the service classes that encapsulate the business logic for each entity.
        //These services will use the repositories to perform CRUD operations on the database.

        //service layer basically acts as an intermediary between the controllers (or any other entry point) and the data access layer (repositories).
        //repositories are responsible for interacting with the database and performing CRUD operations, while services contain the business logic and orchestrate the operations using the repositories.
        //we need service layer and repository layer to separate concerns, promote code reusability, and make the application more maintainable and testable.


        using var provider = services.BuildServiceProvider();
        //BuildServiceProvider is a method that builds the service provider from the registered services.
        //it basically creates an instance of the service provider that can be used to resolve the registered services and their dependencies.
        //Registered services are the services that we have added to the service collection using methods like AddScoped, AddSingleton, etc.
        //lazy loading is a design pattern that defers the initialization of an object until it is actually needed.
        //In this case, the service provider will only create instances of the services when they are requested, rather than creating them all at once during application startup.
        using var scope = provider.CreateScope();
        //CreateScope is a method that creates a new scope for the services. A scope is a boundary within which scoped services are created and disposed of.
        //here, the scope is from the using statement, which means that the scope will be disposed of at the end of the using block, releasing any resources held by the scoped services.

        var customerService = scope.ServiceProvider.GetRequiredService<CustomerService>();
        var employeeService = scope.ServiceProvider.GetRequiredService<EmployeeService>();
        var productService = scope.ServiceProvider.GetRequiredService<ProductService>();
        var orderService = scope.ServiceProvider.GetRequiredService<OrderService>();
        var orderItemService = scope.ServiceProvider.GetRequiredService<OrderItemService>();
        var paymentService = scope.ServiceProvider.GetRequiredService<PaymentService>();

        //these lines are resolving the registered services from the service provider within the created scope.
        //The GetRequiredService method is used to retrieve the instances of the services, and it will throw an exception if the service is not registered.


        // Perform CRUD operations 
        //what i am doing is performing CRUD operations using the service layer, which in turn uses the repository layer to interact with the database.
        //crud operations are present in the service layer, which is responsible for handling the business logic and orchestrating the operations using the repositories.
        //here, i am just demonstrating how to use the service layer to perform CRUD operations on the entities in the database.
        //program.cs is the entry point of the console application, and it sets up the necessary services, repositories, and models to interact with the database using Entity Framework Core.
        //so thats why i am performing CRUD operations in the Program.cs file, to demonstrate how to use the service layer and repository layer to interact with the database.
        //this is like a test driver
        // CREATE

        var customer = new StgCustomer
        {
            CustomerId = 1032,
            CustomerName = "Test Customer",
            Email = "test@example.com",
            City = "Hyderabad",
            State = "Telangana",
            JoinDate = new DateOnly(2026, 12, 1)
        };

        await customerService.AddAsync(customer);

        var employee = new StgEmployee
        {
            EmployeeId = 510,
            EmployeeName = "Test Employee",
            JobTitle = "Sales Executive",
            OfficeLocation = "Hyderabad",
            HireDate = new DateOnly(2026, 12, 1)
        };

        await employeeService.AddAsync(employee);

        var product = new StgProduct
        {
            ProductId = 215,
            ProductName = "Test Product",
            Category = "Electronics",
            UnitPrice = 1000,
            StockQuantity = 20
        };

        await productService.AddAsync(product);

        var order = new StgOrder
        {
            OrderId = 3067,
            CustomerId = 1032,
            EmployeeId = 510,
            OrderDate = new DateOnly(2026, 12, 1),
            OrderStatus = "Pending"
        };

        await orderService.AddAsync(order);

        var orderItem = new StgOrderitem
        {
            OrderItemId = 125,
            OrderId = 3067,
            ProductId = 215,
            Quantity = 2,
            UnitPriceAtSale = 1000,
            DiscountPercent = 0
        };

        await orderItemService.AddAsync(orderItem);

        var payment = new StgPayment
        {
            PaymentId = 7062,
            OrderId = 3067,
            PaymentDate = new DateOnly(2026, 12, 1),
            Amount = 2000,
            PaymentMethod = "UPI",
            PaymentStatus = "Paid"
        };

        await paymentService.AddAsync(payment);

        Console.WriteLine("CREATE operations completed.");

        // READ

        var customers = await customerService.GetAllAsync();
        var employees = await employeeService.GetAllAsync();
        var products = await productService.GetAllAsync();
        var orders = await orderService.GetAllAsync();
        var orderItems = await orderItemService.GetAllAsync();
        var payments = await paymentService.GetAllAsync();

        Console.WriteLine($"Customers: {customers.Count}");
        Console.WriteLine($"Employees: {employees.Count}");
        Console.WriteLine($"Products: {products.Count}");
        Console.WriteLine($"Orders: {orders.Count}");
        Console.WriteLine($"Order Items: {orderItems.Count}");
        Console.WriteLine($"Payments: {payments.Count}");

        // UPDATE

        customer.City = "Bangalore";
        await customerService.UpdateAsync(customer);

        employee.JobTitle = "Manager";
        await employeeService.UpdateAsync(employee);

        product.UnitPrice = 1500;
        await productService.UpdateAsync(product);

        order.OrderStatus = "Completed";
        await orderService.UpdateAsync(order);

        orderItem.Quantity = 3;
        await orderItemService.UpdateAsync(orderItem);

        payment.PaymentStatus = "Paid";
        await paymentService.UpdateAsync(payment);

        Console.WriteLine("UPDATE operations completed.");

        // DELETE - CHILD RECORDS FIRST

        await paymentService.DeleteAsync(7062);
        await orderItemService.DeleteAsync(125);
        await orderService.DeleteAsync(3067);

        await productService.DeleteAsync(215);
        await employeeService.DeleteAsync(510);
        await customerService.DeleteAsync(1032);

        Console.WriteLine("DELETE operations completed.");
        Console.WriteLine("All CRUD operations completed successfully.");
    }
}

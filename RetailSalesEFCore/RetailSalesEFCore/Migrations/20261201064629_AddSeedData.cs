using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RetailSalesEFCore.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //Up method is used to apply the migration and add seed data to the database.
            // Insert seed data into the stg_customers table
            // We are overriding the Up method to insert seed data into the database tables. The InsertData method is used to specify the table name, columns, and values for each record we want to insert.
            // MigrationBuilder is a class provided by Entity Framework Core that allows us to define operations to be performed on the database schema during a migration.
            
            migrationBuilder.InsertData(
                table: "stg_customers",
                columns: new[] { "CustomerID", "City", "CustomerName", "Email", "JoinDate", "State" },
                values: new object[] { 1031, "Hyderabad", "Arjun Mehta", "arjun@example.com", new DateOnly(2026, 11, 1), "Telangana" });

            migrationBuilder.InsertData(
                table: "stg_employees",
                columns: new[] { "EmployeeID", "EmployeeName", "HireDate", "JobTitle", "OfficeLocation" },
                values: new object[] { 509, "Sneha Rao", new DateOnly(2024, 5, 10), "Sales Executive", "Hyderabad" });

            migrationBuilder.InsertData(
                table: "stg_products",
                columns: new[] { "ProductID", "Category", "ProductName", "StockQuantity", "UnitPrice" },
                values: new object[,]
                {
                    { 213, "Electronics", "Wireless Mouse", 50, 1200m },
                    { 214, "Electronics", "Mechanical Keyboard", 30, 3500m }
                });

            migrationBuilder.InsertData(
                table: "stg_orders",
                columns: new[] { "OrderID", "CustomerID", "EmployeeID", "OrderDate", "OrderStatus" },
                values: new object[] { 3066, 1031, 509, new DateOnly(2026, 12, 1), "Completed" });

            migrationBuilder.InsertData(
                table: "stg_orderitems",
                columns: new[] { "OrderItemID", "DiscountPercent", "OrderID", "ProductID", "Quantity", "UnitPriceAtSale" },
                values: new object[,]
                {
                    { 123, 10m, 3066, 213, 2, 1200m },
                    { 124, 5m, 3066, 214, 1, 3500m }
                });

            migrationBuilder.InsertData(
                table: "stg_payments",
                columns: new[] { "PaymentID", "Amount", "OrderID", "PaymentDate", "PaymentMethod", "PaymentStatus" },
                values: new object[] { 7061, 5485m, 3066, new DateOnly(2026, 12, 1), "UPI", "Paid" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Down method is used to revert the changes made by the Up method. It deletes the seed data from the database tables.
            //this occurs when uninstall the migration or roll back to a previous migration state. The DeleteData method is used to specify the table name, key column, and key value for each record we want to delete.
            //migrationBuilder has InsertData and DeleteData methods to add and remove seed data from the database tables during migrations
            migrationBuilder.DeleteData(
                table: "stg_orderitems",
                keyColumn: "OrderItemID",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "stg_orderitems",
                keyColumn: "OrderItemID",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "stg_payments",
                keyColumn: "PaymentID",
                keyValue: 7061);

            migrationBuilder.DeleteData(
                table: "stg_orders",
                keyColumn: "OrderID",
                keyValue: 3066);

            migrationBuilder.DeleteData(
                table: "stg_products",
                keyColumn: "ProductID",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "stg_products",
                keyColumn: "ProductID",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "stg_customers",
                keyColumn: "CustomerID",
                keyValue: 1031);

            migrationBuilder.DeleteData(
                table: "stg_employees",
                keyColumn: "EmployeeID",
                keyValue: 509);
        }
    }
}

using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RetailSalesEFCore.Models;

namespace RetailSalesEFCore.Data;

public partial class RetailSalesContext : DbContext
{
    public RetailSalesContext(DbContextOptions<RetailSalesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<StgCustomer> StgCustomers { get; set; }

    public virtual DbSet<StgEmployee> StgEmployees { get; set; }

    public virtual DbSet<StgOrder> StgOrders { get; set; }

    public virtual DbSet<StgOrderitem> StgOrderitems { get; set; }

    public virtual DbSet<StgPayment> StgPayments { get; set; }

    public virtual DbSet<StgProduct> StgProducts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StgCustomer>(entity =>
        {
            entity.HasKey(e => e.CustomerId);

            entity.ToTable("stg_customers");

            entity.Property(e => e.CustomerId)
                .ValueGeneratedNever()
                .HasColumnName("CustomerID");
            entity.Property(e => e.City).HasMaxLength(60);
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.State).HasMaxLength(60);
        });

        modelBuilder.Entity<StgEmployee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId);

            entity.ToTable("stg_employees");

            entity.Property(e => e.EmployeeId)
                .ValueGeneratedNever()
                .HasColumnName("EmployeeID");
            entity.Property(e => e.EmployeeName).HasMaxLength(100);
            entity.Property(e => e.JobTitle).HasMaxLength(60);
            entity.Property(e => e.OfficeLocation).HasMaxLength(60);
        });

        modelBuilder.Entity<StgOrder>(entity =>
        {
            entity.HasKey(e => e.OrderId);

            entity.ToTable("stg_orders");

            entity.Property(e => e.OrderId)
                .ValueGeneratedNever()
                .HasColumnName("OrderID");
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.OrderStatus).HasMaxLength(30);

            entity.HasOne(d => d.Customer).WithMany(p => p.StgOrders)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_orders_customers");

            entity.HasOne(d => d.Employee).WithMany(p => p.StgOrders)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_orders_employees");
        });

        modelBuilder.Entity<StgOrderitem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId);

            entity.ToTable("stg_orderitems");

            entity.Property(e => e.OrderItemId)
                .ValueGeneratedNever()
                .HasColumnName("OrderItemID");
            entity.Property(e => e.DiscountPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.UnitPriceAtSale).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Order).WithMany(p => p.StgOrderitems)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_orderitems_orders");

            entity.HasOne(d => d.Product).WithMany(p => p.StgOrderitems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_orderitems_products");
        });

        modelBuilder.Entity<StgPayment>(entity =>
        {
            entity.HasKey(e => e.PaymentId);

            entity.ToTable("stg_payments");

            entity.Property(e => e.PaymentId)
                .ValueGeneratedNever()
                .HasColumnName("PaymentID");
            entity.Property(e => e.Amount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.PaymentMethod).HasMaxLength(40);
            entity.Property(e => e.PaymentStatus).HasMaxLength(30);

            entity.HasOne(d => d.Order).WithMany(p => p.StgPayments)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_payments_orders");
        });

        modelBuilder.Entity<StgProduct>(entity =>
        {
            entity.HasKey(e => e.ProductId);
            entity.ToTable("stg_products");

            entity.Property(e => e.ProductId)
                .ValueGeneratedNever()
                .HasColumnName("ProductID");
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.ProductName).HasMaxLength(100);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");
        });

        // SEED DATA

        modelBuilder.Entity<StgCustomer>().HasData(
            new StgCustomer
            {
                CustomerId = 1031,
                CustomerName = "Arjun Mehta",
                Email = "arjun@example.com",
                City = "Hyderabad",
                State = "Telangana",
                JoinDate = new DateOnly(2026, 11, 1)
            }
        );

        modelBuilder.Entity<StgEmployee>().HasData(
            new StgEmployee
            {
                EmployeeId = 509,
                EmployeeName = "Sneha Rao",
                JobTitle = "Sales Executive",
                OfficeLocation = "Hyderabad",
                HireDate = new DateOnly(2024, 5, 10)
            }
        );

        modelBuilder.Entity<StgProduct>().HasData(
            new StgProduct
            {
                ProductId = 213,
                ProductName = "Wireless Mouse",
                Category = "Electronics",
                UnitPrice = 1200,
                StockQuantity = 50
            },
            new StgProduct
            {
                ProductId = 214,
                ProductName = "Mechanical Keyboard",
                Category = "Electronics",
                UnitPrice = 3500,
                StockQuantity = 30
            }
        );

        modelBuilder.Entity<StgOrder>().HasData(
            new StgOrder
            {
                OrderId = 3066,
                CustomerId = 1031,
                EmployeeId = 509,
                OrderDate = new DateOnly(2026, 12, 1),
                OrderStatus = "Completed"
            }
        );

        modelBuilder.Entity<StgOrderitem>().HasData(
            new StgOrderitem
            {
                OrderItemId = 123,
                OrderId = 3066,
                ProductId = 213,
                Quantity = 2,
                UnitPriceAtSale = 1200,
                DiscountPercent = 10
            },
            new StgOrderitem
            {
                OrderItemId = 124,
                OrderId = 3066,
                ProductId = 214,
                Quantity = 1,
                UnitPriceAtSale = 3500,
                DiscountPercent = 5
            }
        );

        modelBuilder.Entity<StgPayment>().HasData(
            new StgPayment
            {
                PaymentId = 7061,
                OrderId = 3066,
                PaymentDate = new DateOnly(2026, 12, 1),
                Amount = 5485,
                PaymentMethod = "UPI",
                PaymentStatus = "Paid"
            }
        );

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

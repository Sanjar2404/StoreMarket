using Microsoft.EntityFrameworkCore;
using StoreApp.Application.Data;
using StoreApp.Entities.Models;
using StoreApp.SqlServer.Configurations;

namespace StoreApp.SqlServer;

public class StoreDbContext : DbContext, IAppDbContext
{
    public required DbSet<Product> Products { get; init; }

    public required DbSet<Customer> Customers { get; init; } 

    public required DbSet<Company> Companies { get; init; }
    
    public required DbSet<CustomerTransation> CustomerTransations { get; init; }
    
    public required DbSet<Invoice> Invoices { get; init; }
    
    public required DbSet<InvoiceItem> InvoiceItems { get; init; }
    
    public required DbSet<Stock> Stocks { get; init; }
    
    public required DbSet<StockTransation> StockTransations { get; init; }
    
    public required DbSet<Warehouse> Warehouses { get; init; }

    public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        modelBuilder.ApplyConfiguration(new CompanyConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerTransationConfiguration());
        modelBuilder.ApplyConfiguration(new InvoiceConfiguration());
        modelBuilder.ApplyConfiguration(new InvoiceItemConfiguration());
        modelBuilder.ApplyConfiguration(new StockConfiguration());
        modelBuilder.ApplyConfiguration(new StockTransationConfiguration());
        modelBuilder.ApplyConfiguration(new WarehouseConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}
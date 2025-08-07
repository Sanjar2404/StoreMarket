
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using StoreApp.Entities.Models;
using System.Collections.Generic;

namespace StoreApp.Application.Data;

public interface IAppDbContext
{
    DbSet<Product> Products { get; }
    DbSet<Customer> Customers { get; }
    DbSet<Company> Companies { get; }
    DbSet<CustomerTransation> CustomerTransations { get; }
    DbSet<Invoice> Invoices { get; }
    DbSet<InvoiceItem> InvoiceItems { get; }
    DbSet<Stock> Stocks { get; }
    DbSet<StockTransation> StockTransations { get; }
    DbSet<Warehouse> Warehouses { get; }
    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreApp.Entities.Models;

namespace StoreApp.SqlServer.Configurations
{
    public class StockConfiguration : IEntityTypeConfiguration<Stock>
    {
        public void Configure(EntityTypeBuilder<Stock> builder)
        {
            builder.HasKey(s => s.Id);
            
            builder.HasIndex(s => new { s.WarehouseId, s.ProductId })
                .IsUnique();
            
            builder.Property(s => s.CurrentQuantity)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            
            builder.HasOne(s => s.Warehouse)
                .WithMany()
                .HasForeignKey(s => s.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasOne(s => s.Product)
                .WithMany()
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasMany(s => s.StockTransations)
                .WithOne(st => st.Stock)
                .HasForeignKey(st => st.StockId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
} 
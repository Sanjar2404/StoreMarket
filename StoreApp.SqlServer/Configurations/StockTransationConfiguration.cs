using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreApp.Entities.Models;

namespace StoreApp.SqlServer.Configurations
{
    public class StockTransationConfiguration : IEntityTypeConfiguration<StockTransation>
    {
        public void Configure(EntityTypeBuilder<StockTransation> builder)
        {
            builder.HasKey(st => st.Id);
            
            builder.Property(st => st.Quantity)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            
            builder.HasOne(st => st.Stock)
                .WithMany(s => s.StockTransations)
                .HasForeignKey(st => st.StockId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasOne(st => st.Invoice)
                .WithMany()
                .HasForeignKey(st => st.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
} 
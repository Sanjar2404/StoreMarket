using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreApp.Entities.Models;

namespace StoreApp.SqlServer.Configurations
{
    public class CustomerTransationConfiguration : IEntityTypeConfiguration<CustomerTransation>
    {
        public void Configure(EntityTypeBuilder<CustomerTransation> builder)
        {
            builder.HasKey(ct => ct.Id);
            
            builder.Property(ct => ct.Quantity)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            
            builder.HasOne(ct => ct.Customer)
                .WithMany(c => c.CustomerTransations)
                .HasForeignKey(ct => ct.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasOne(ct => ct.Invoice)
                .WithMany()
                .HasForeignKey(ct => ct.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
} 
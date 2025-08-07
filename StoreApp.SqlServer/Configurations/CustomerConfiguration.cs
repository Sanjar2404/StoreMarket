using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreApp.Entities.Models;

namespace StoreApp.SqlServer.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
           builder.HasKey(c => c.Id);
            builder.Property(c => c.Name)
                
                .HasMaxLength(100);
            builder.Property(c => c.PhoneNumber)
                .HasMaxLength(15);
            builder.Property(c => c.Balance)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);
            builder.Property(c => c.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
            builder.Property(c => c.UpdatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .ValueGeneratedOnAddOrUpdate();

            builder.Property(x => x.CompanyId).IsRequired(false);

            builder.HasOne(c => c.Company)
                .WithMany(comp => comp.Customers)
                .HasForeignKey(c => c.CompanyId);
        }
    }
}

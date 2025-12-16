using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.DataAccess.EntityTypeConfig
{
    public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.ToTable("Suppliers");
            builder.HasKey(s => s.Id);

            builder.Property(s => s.SupplierName).IsRequired().HasMaxLength(100);
            builder.Property(s => s.ContactPerson).HasMaxLength(100);
            builder.Property(s => s.Phone).HasMaxLength(20);
            builder.Property(s => s.Email).HasMaxLength(100);
            builder.Property(s => s.Address).HasMaxLength(200);
            builder.Property(s => s.IsActive).HasDefaultValue(true);
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.HasOne(s => s.Tenant)
                   .WithMany(t => t.Suppliers)
                   .HasForeignKey(s => s.TenantId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Seed data
            builder.HasData(
                new Supplier
                {
                    Id = 1,
                    SupplierName = "ABC Suppliers",
                    ContactPerson = "John Doe",
                    Phone = "0123456789",
                    Email = "abc@example.com",
                    Address = "123 Main Street",
                    TenantId = 1,
                    IsActive = true
                },
                new Supplier
                {
                    Id = 2,
                    SupplierName = "XYZ Traders",
                    ContactPerson = "Jane Smith",
                    Phone = "0987654321",
                    Email = "xyz@example.com",
                    Address = "456 Market Road",
                    TenantId = 1,
                    IsActive = true
                }
            );
        }
    }
}

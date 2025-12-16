using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.DataAccess.EntityTypeConfig
{
    public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
    {
        public void Configure(EntityTypeBuilder<Tenant> builder)
        {
            builder.ToTable("Tenants");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Name).IsRequired().HasMaxLength(100);
            builder.Property(t => t.Code).IsRequired().HasMaxLength(20);
            builder.HasIndex(t => t.Code).IsUnique();
            builder.Property(t => t.IsActive).HasDefaultValue(true);
            builder.Property(t => t.CreatedAt).HasDefaultValueSql("GETDATE()");

            // Seed data
            builder.HasData(
                new Tenant { Id = 1, Name = "Default Tenant", Code = "TENANT01", IsActive = true },
                new Tenant { Id = 2, Name = "Secondary Tenant", Code = "TENANT02", IsActive = true }
            );
        }
    }

}

using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.DataAccess.EntityTypeConfig
{
    public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
        {
            builder.ToTable("PurchaseOrders");
            builder.HasKey(po => po.Id);

            builder.Property(po => po.DocumentNumber).IsRequired().HasMaxLength(10);
            builder.Property(po => po.OrderNumber).IsRequired().HasMaxLength(10);
            builder.Property(po => po.Notes).HasMaxLength(200);
            builder.Property(po => po.Subtotal).HasColumnType("decimal(9,2)");
            builder.Property(po => po.Discount).HasColumnType("decimal(9,2)");
            builder.Property(po => po.NetTotal).HasColumnType("decimal(9,2)");

            builder.HasOne(po => po.Tenant)
                   .WithMany(t => t.PurchaseOrders)
                   .HasForeignKey(po => po.TenantId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(po => po.Supplier)
                   .WithMany(s => s.PurchaseOrders)
                   .HasForeignKey(po => po.SupplierId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

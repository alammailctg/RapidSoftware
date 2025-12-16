using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.DataAccess.EntityTypeConfig
{
    public class PurchaseOrderDetailConfiguration : IEntityTypeConfiguration<PurchaseOrderDetail>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrderDetail> builder)
        {
            builder.ToTable("PurchaseOrderDetails");
            builder.HasKey(pod => pod.Id);

            builder.Property(pod => pod.Qty).HasColumnType("decimal(9,2)");
            builder.Property(pod => pod.Cost).HasColumnType("decimal(9,2)");
            builder.Property(pod => pod.Amount).HasColumnType("decimal(9,2)");

            builder.HasOne(pod => pod.PurchaseOrder)
                   .WithMany(po => po.PurchaseOrderDetails)
                   .HasForeignKey(pod => pod.OrderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pod => pod.Item)
                   .WithMany(i => i.PurchaseOrderDetails)
                   .HasForeignKey(pod => pod.ItemId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pod => pod.Unit)
                   .WithMany(u => u.PurchaseOrderDetails)
                   .HasForeignKey(pod => pod.UnitId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }

}

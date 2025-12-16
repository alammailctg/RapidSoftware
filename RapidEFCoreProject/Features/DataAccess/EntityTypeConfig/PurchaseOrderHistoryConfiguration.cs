using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.DataAccess.EntityTypeConfig
{
    public class PurchaseOrderHistoryConfiguration : IEntityTypeConfiguration<PurchaseOrderHistory>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrderHistory> builder)
        {
            builder.ToTable("PurchaseOrderHistories");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.DocumentNumber)
                   .IsRequired()
                   .HasMaxLength(10);

            builder.Property(p => p.OrderNumber)
                   .IsRequired()
                   .HasMaxLength(10);

            builder.Property(p => p.Notes)
                   .HasMaxLength(200);

            builder.Property(p => p.Browser)
                   .IsRequired()
                   .HasMaxLength(10);

            builder.Property(p => p.Location)
                   .IsRequired()
                   .HasMaxLength(40);

            builder.Property(p => p.DeviceIP)
                   .IsRequired()
                   .HasMaxLength(15);

            builder.Property(p => p.DeviceName)
                   .IsRequired()
                   .HasMaxLength(10);

            builder.Property(p => p.Subtotal).HasColumnType("decimal(9,2)");
            builder.Property(p => p.Discount).HasColumnType("decimal(9,2)");
            builder.Property(p => p.NetTotal).HasColumnType("decimal(9,2)");
            builder.Property(p => p.Qty).HasColumnType("decimal(9,2)");
            builder.Property(p => p.Cost).HasColumnType("decimal(9,2)");
            builder.Property(p => p.Amount).HasColumnType("decimal(9,2)");
            builder.Property(p => p.Latitude).HasColumnType("decimal(9,6)");
            builder.Property(p => p.Longitude).HasColumnType("decimal(9,6)");

            builder.Property(p => p.ExportMediaId)
                   .HasColumnType("tinyint");

            builder.Property(p => p.ExportMediaType)
                   .HasMaxLength(8)
                   .IsUnicode(false)
                   .IsRequired(false);

            builder.Property(p => p.ExportMediaURL)
                   .HasColumnType("varchar(max)")
                   .IsRequired(false);

            
            builder.HasOne(p => p.PurchaseOrder)
                   .WithMany(po => po.Histories)
                   .HasForeignKey(p => p.OrderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Supplier)
                   .WithMany()
                   .HasForeignKey(p => p.SupplierId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Unit)
                   .WithMany(u => u.PurchaseOrderHistories)
                   .HasForeignKey(p => p.UnitId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Item)
                   .WithMany(i => i.PurchaseOrderHistories)
                   .HasForeignKey(p => p.ItemId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

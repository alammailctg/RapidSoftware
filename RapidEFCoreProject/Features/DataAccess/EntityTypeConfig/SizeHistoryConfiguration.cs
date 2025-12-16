using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using RapidEFCoreProject.Features.DomainModel;

namespace RapidEFCoreProject.Features.DataAccess.EntityTypeConfig
{
    public class SizeHistoryConfiguration : IEntityTypeConfiguration<SizeHistory>
    {
        public void Configure(EntityTypeBuilder<SizeHistory> builder)
        {
            // Table name
            builder.ToTable("SizeHistories");

            // Primary Key
            builder.HasKey(sh => sh.Id);

            // Properties
            builder.Property(sh => sh.Code)
                   .HasMaxLength(6)
                   .IsRequired();

            builder.Property(sh => sh.Name)
                   .HasMaxLength(40)
                   .IsRequired();

            builder.Property(sh => sh.Browser)
                   .HasMaxLength(10)
                   .IsRequired();

            builder.Property(sh => sh.Location)
                   .HasMaxLength(40)
                   .IsRequired();

            builder.Property(sh => sh.DeviceIP)
                   .HasMaxLength(15)
                   .IsRequired();

            builder.Property(sh => sh.DeviceName)
                   .HasMaxLength(10)
                   .IsRequired();

            builder.Property(sh => sh.LocationURL)
                   .HasColumnType("nvarchar(max)")
                   .IsRequired();

            builder.Property(sh => sh.ExportTypeId)
                   .HasMaxLength(5).IsRequired(false);

            builder.Property(sh => sh.ActionTypeId)
            .IsRequired();

            builder.Property(sh => sh.ExportTo)
                   .HasMaxLength(30).IsRequired(false);

            builder.Property(sh => sh.SourceURL)
                   .HasColumnType("nvarchar(max)").IsRequired(false);

            builder.Property(sh => sh.Latitude)
                   .HasColumnType("decimal(9,6)")
                   .IsRequired();

            builder.Property(sh => sh.Longitude)
                   .HasColumnType("decimal(9,6)")
                   .IsRequired();

            builder.Property(sh => sh.IsDefault)
                   .IsRequired();

            builder.Property(sh => sh.IsDraft)
                   .IsRequired();

            builder.Property(sh => sh.ActionAt)
                   .HasDefaultValueSql("SYSUTCDATETIME()") // default value
                   .IsRequired();

            // Foreign Keys
            builder.HasOne(sh => sh.Size)
                   .WithMany(s => s.SizeHistories)
                   .HasForeignKey(sh => sh.SizeId)
                   .OnDelete(DeleteBehavior.Cascade);

          }
    }
}

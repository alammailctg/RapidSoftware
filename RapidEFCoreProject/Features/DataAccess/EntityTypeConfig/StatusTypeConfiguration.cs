using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using RapidEFCoreProject.Features.DomainModel;

namespace RapidEFCoreProject.Features.DataAccess.EntityTypeConfig
{
    public class StatusTypeConfiguration : IEntityTypeConfiguration<StatusType>
    {
        public void Configure(EntityTypeBuilder<StatusType> builder)
        {
            builder.ToTable("StatusTypes");

            // Primary Key
            builder.HasKey(st => st.Id);

            // Properties
            builder.Property(st => st.Name)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(st => st.IsActive)
                   .IsRequired();

            builder.Property(st => st.CreatedAt)
                   .HasDefaultValueSql("SYSUTCDATETIME()")
                   .IsRequired();

            // Seed some default StatusTypes
            builder.HasData(
                new StatusType { Id = 1, Name = "Created", IsActive = true },
                new StatusType { Id = 2, Name = "Updated", IsActive = true },
                new StatusType { Id = 3, Name = "Deleted", IsActive = true },
                new StatusType { Id = 4, Name = "Draft", IsActive = true }
            );
        }
    }
}

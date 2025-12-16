using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using RapidEFCoreProject.Features.DomainModel;

namespace RapidEFCoreProject.Features.DataAccess.EntityTypeConfig
{
    public class SizeMasterConfiguration : IEntityTypeConfiguration<SizeMaster>
    {
        public void Configure(EntityTypeBuilder<SizeMaster> builder)
        {
            // Table name
            builder.ToTable("Sizes");

            // Primary Key
            builder.HasKey(s => s.Id);

            // Properties
            builder.Property(s => s.Code)
                   .HasMaxLength(6)
                   .IsRequired();

            builder.Property(s => s.Name)
                   .HasMaxLength(20)
                   .IsRequired();

            builder.Property(s => s.IsDefault)
                   .IsRequired();

            builder.Property(s => s.IsDraft)
                   .IsRequired();

            // Foreign Keys
            builder.HasOne(s => s.Language)
                   .WithMany(l => l.Sizes)
                   .HasForeignKey(s => s.LanguageId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.StatusType)
                   .WithMany(st => st.Sizes)
                   .HasForeignKey(s => s.StatusTypeId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Unique Constraints
            builder.HasIndex(s => s.Code)
                   .IsUnique();
        }
    }
}

using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using RapidEFCoreProject.Features.DomainModel;

namespace RapidEFCoreProject.Features.DataAccess.EntityTypeConfig
{
    public class LanguageConfiguration : IEntityTypeConfiguration<Language>
    {
        public void Configure(EntityTypeBuilder<Language> builder)
        {
            builder.ToTable("Languages");

            // Primary Key
            builder.HasKey(l => l.Id);

            // Properties
            builder.Property(l => l.Code)
                   .HasMaxLength(5)
                   .IsRequired();

            builder.Property(l => l.Name)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(l => l.IsDefault)
                   .IsRequired();

            builder.Property(l => l.IsActive)
                   .IsRequired();

            builder.Property(l => l.CreatedAt)
                   .HasDefaultValueSql("SYSUTCDATETIME()")
                   .IsRequired();

            // Unique constraint
            builder.HasIndex(l => l.Code)
                   .IsUnique();

            // Seed some default languages
            builder.HasData(
                new Language { Id = 1, Code = "EN", Name = "English", IsDefault = true, IsActive = true },
                new Language { Id = 2, Code = "BN", Name = "Bengali", IsDefault = false, IsActive = true },
                new Language { Id = 3, Code = "AR", Name = "Arabic", IsDefault = false, IsActive = true },
                new Language { Id = 4, Code = "UR", Name = "Urdu", IsDefault = false, IsActive = true },
                new Language { Id = 5, Code = "HI", Name = "Hindi", IsDefault = false, IsActive = true },
                new Language { Id = 6, Code = "GR", Name = "Greek", IsDefault = false, IsActive = true }
            );
        }
    }

}
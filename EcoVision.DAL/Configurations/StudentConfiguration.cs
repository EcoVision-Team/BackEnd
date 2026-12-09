using EcoVision.Models.Constants;
using EcoVision.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoVision.DAL.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> b)
    {
        b.ToTable("Students");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).IsRequired().HasMaxLength(ValidationConstants.NameMaxLength);
        b.Property(x => x.Email).IsRequired().HasMaxLength(ValidationConstants.EmailMaxLength);
        b.Property(x => x.PasswordHash).IsRequired().HasMaxLength(ValidationConstants.PasswordHashMaxLength);
        b.Property(x => x.SecurityStamp).IsRequired().HasMaxLength(ValidationConstants.SecurityStampLength);
        b.Property(x => x.PasswordResetTokenHash).HasMaxLength(ValidationConstants.ResetTokenHashLength);

        // Last line of defence against duplicate emails (e.g. two requests racing each other)
        b.HasIndex(x => x.Email).IsUnique();
    }
}
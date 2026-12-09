using EcoVision.Models.Constants;
using EcoVision.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoVision.DAL.Configurations;

public class StudentRefreshTokenConfiguration : IEntityTypeConfiguration<StudentRefreshToken>
{
    public void Configure(EntityTypeBuilder<StudentRefreshToken> b)
    {
        b.ToTable("StudentRefreshTokens");
        b.HasKey(x => x.Id);

        b.Property(x => x.TokenHash).IsRequired().HasMaxLength(ValidationConstants.RefreshTokenHashLength);
        b.Property(x => x.RowVersion).IsRowVersion();

        // We look tokens up by hash on every refresh, so it needs an index
        b.HasIndex(x => x.TokenHash).IsUnique();

        // Deleting a student removes their refresh tokens too
        b.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
    }
}

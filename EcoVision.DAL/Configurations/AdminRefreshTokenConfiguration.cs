using EcoVision.Models.Constants;
using EcoVision.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoVision.DAL.Configurations;

public class AdminRefreshTokenConfiguration : IEntityTypeConfiguration<AdminRefreshToken>
{
    public void Configure(EntityTypeBuilder<AdminRefreshToken> b)
    {
        b.ToTable("AdminRefreshTokens");
        b.HasKey(x => x.Id);

        b.Property(x => x.TokenHash).IsRequired().HasMaxLength(ValidationConstants.RefreshTokenHashLength);
        b.Property(x => x.RowVersion).IsRowVersion();

        // We look tokens up by hash on every refresh, so it needs an index
        b.HasIndex(x => x.TokenHash).IsUnique();

        // Deleting a Admin removes their refresh tokens too
        b.HasOne(x => x.Admin).WithMany().HasForeignKey(x => x.AdminId).OnDelete(DeleteBehavior.Cascade);
    }
}

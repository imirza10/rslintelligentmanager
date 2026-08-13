using BitXperts.Games.Rsl.Core.Features.RampUp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BitXperts.Games.Rslim.Infrastructure.Features.RampUp;

internal class RampUpStepConfigurations : IEntityTypeConfiguration<RampUpStep>
{
    public void Configure(EntityTypeBuilder<RampUpStep> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).IsRequired().HasMaxLength(256);
        builder.Property(e => e.Description).HasMaxLength(1024);
    }
}

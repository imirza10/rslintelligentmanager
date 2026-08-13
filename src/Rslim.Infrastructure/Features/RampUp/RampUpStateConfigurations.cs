using BitXperts.Games.Rsl.Core.Features.RampUp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BitXperts.Games.Rslim.Infrastructure.Features.RampUp;

internal class RampUpStateConfigurations : IEntityTypeConfiguration<RampUpState>
{
    public void Configure(EntityTypeBuilder<RampUpState> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.StepId).IsRequired();
        builder.Property(e => e.Status).IsRequired().HasMaxLength(50).HasDefaultValue("Pending");
        builder.Property(e => e.LastUpdated);

        builder.HasOne(e => e.Step)
               .WithMany()
               .HasForeignKey(e => e.StepId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
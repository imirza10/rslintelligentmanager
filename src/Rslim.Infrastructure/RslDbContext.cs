using BitXperts.Games.Rsl.Core.Features.RampUp;
using Microsoft.EntityFrameworkCore;

namespace BitXperts.Games.Rslim.Infrastructure;

public class RslDbContext(DbContextOptions<RslDbContext> options) : DbContext(options)
{
    public DbSet<RampUpStep> RampUpSteps { get; set; }

    public DbSet<RampUpState> RampUpStates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RslDbContext).Assembly);
    }
}

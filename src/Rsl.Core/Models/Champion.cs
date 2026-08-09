namespace BitXperts.Games.Rsl.Core.Models;

public class Champion
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string Name { get; set; } = string.Empty;

    public int Level { get; set; } = 1;

    public int FactionId { get; set; } = 0;

    public int RarityId { get; set; }

    public ChampionRole Role { get; set; }

    public List<ChampionStats> Stats { get; set; } = [];

    public ChampionStats BaseStats => Stats.FirstOrDefault(s => s.Source?.Name == "Base") ?? new ChampionStats();
}

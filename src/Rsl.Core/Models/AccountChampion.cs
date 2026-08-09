namespace BitXperts.Games.Rsl.Core.Models;

public class AccountChampion
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public int AccountId { get; set; }

    public int ChampionId { get; set; }

    public int Level { get; set; } = 1;

    public int Rank { get; set; } = 1;

    public int Stars { get; set; } = 1;

    public int Count { get; set; } = 0;

    public Champion? Champion { get; set; }

    public List<ChampionStats> Stats { get; set; } = [];

    public ChampionStats? BaseStats => Stats.FirstOrDefault(s => s.Source?.Name == "Base");
}
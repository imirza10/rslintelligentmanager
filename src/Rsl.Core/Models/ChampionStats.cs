namespace BitXperts.Games.Rsl.Core.Models;

public class ChampionStats
{
    public int Hp { get; set; }

    public int Atk { get; set; }

    public int Def { get; set; }

    public int Spd { get; set; }

    public int CritRate { get; set; }

    public int CritDmg { get; set; }

    public int Resistance { get; set; }

    public int Accuracy { get; set; }

    public int SourceId { get; set; }

    public string AccountChampionId { get; set; } = string.Empty;

    public ChampionStatsSource? Source { get; set; }
}

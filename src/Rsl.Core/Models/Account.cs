namespace BitXperts.Games.Rsl.Core.Models;

public class Account
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string PlariumName { get; set; } = string.Empty;

    public string PlariumPassword { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<AccountChampion> Roster { get; set; } = [];
}

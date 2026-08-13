namespace BitXperts.Games.Rsl.Core.Features.RampUp;

public class RampUpState
{
    public int Id { get; set; }

    public int StepId { get; set; }

    public string Status { get; set; } = "Pending"; // e.g., Pending, InProgress, Completed

    public DateTime? LastUpdated { get; set; }

    // Navigation property if needed for domain logic
    public RampUpStep? Step { get; set; }
}
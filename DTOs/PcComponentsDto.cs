namespace ApbdCwiczenia5.DTOs;

public sealed class PcComponentsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public IReadOnlyList<PcComponentDto> Components { get; set; } = [];
}

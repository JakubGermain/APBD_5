namespace ApbdCwiczenia5.DTOs;

public sealed class PcComponentDto
{
    public int Amount { get; set; }
    public ComponentDetailsDto Component { get; set; } = null!;
}

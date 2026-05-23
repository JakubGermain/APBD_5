namespace ApbdCwiczenia5.Models;

public sealed class PcComponent
{
    public int PcId { get; set; }
    public string ComponentCode { get; set; } = null!;
    public int Amount { get; set; }
    public Pc Pc { get; set; } = null!;
    public Component Component { get; set; } = null!;
}

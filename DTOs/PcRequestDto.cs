using System.ComponentModel.DataAnnotations;

namespace ApbdCwiczenia5.DTOs;

public sealed class PcRequestDto
{
    [Required]
    [MaxLength(50)]
    public string? Name { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public double? Weight { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int? Warranty { get; set; }

    [Required]
    public DateTime? CreatedAt { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int? Stock { get; set; }
}

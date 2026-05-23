using ApbdCwiczenia5.DTOs;

namespace ApbdCwiczenia5.Services;

public interface IPcService
{
    Task<IReadOnlyList<PcDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<PcComponentsDto?> GetByIdWithComponentsAsync(int id, CancellationToken cancellationToken);
    Task<PcDto> CreateAsync(PcRequestDto request, CancellationToken cancellationToken);
    Task<PcDto?> UpdateAsync(int id, PcRequestDto request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}

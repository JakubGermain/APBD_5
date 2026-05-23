using ApbdCwiczenia5.Data;
using ApbdCwiczenia5.DTOs;
using ApbdCwiczenia5.Models;
using Microsoft.EntityFrameworkCore;

namespace ApbdCwiczenia5.Services;

public sealed class PcService(AppDbContext dbContext) : IPcService
{
    public async Task<IReadOnlyList<PcDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var pcs = await dbContext.Pcs
            .AsNoTracking()
            .OrderBy(pc => pc.Id)
            .Select(pc => new PcDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync(cancellationToken);

        foreach (var pc in pcs)
        {
            pc.Weight = RoundWeight(pc.Weight);
        }

        return pcs;
    }

    public async Task<PcComponentsDto?> GetByIdWithComponentsAsync(int id, CancellationToken cancellationToken)
    {
        var pc = await dbContext.Pcs
            .AsNoTracking()
            .Where(pc => pc.Id == id)
            .Select(pc => new PcComponentsDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock,
                Components = pc.PcComponents
                    .OrderBy(pcComponent => pcComponent.ComponentCode)
                    .Select(pcComponent => new PcComponentDto
                    {
                        Amount = pcComponent.Amount,
                        Component = new ComponentDetailsDto
                        {
                            Code = pcComponent.Component.Code,
                            Name = pcComponent.Component.Name,
                            Description = pcComponent.Component.Description,
                            Manufacturer = new ComponentManufacturerDto
                            {
                                Id = pcComponent.Component.Manufacturer.Id,
                                Abbreviation = pcComponent.Component.Manufacturer.Abbreviation,
                                FullName = pcComponent.Component.Manufacturer.FullName,
                                FoundationDate = pcComponent.Component.Manufacturer.FoundationDate
                            },
                            Type = new ComponentTypeDto
                            {
                                Id = pcComponent.Component.Type.Id,
                                Abbreviation = pcComponent.Component.Type.Abbreviation,
                                Name = pcComponent.Component.Type.Name
                            }
                        }
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (pc is not null)
        {
            pc.Weight = RoundWeight(pc.Weight);
        }

        return pc;
    }

    public async Task<PcDto> CreateAsync(PcRequestDto request, CancellationToken cancellationToken)
    {
        var pc = new Pc();
        ApplyRequest(pc, request);

        dbContext.Pcs.Add(pc);
        await dbContext.SaveChangesAsync(cancellationToken);

        return ToDto(pc);
    }

    public async Task<PcDto?> UpdateAsync(int id, PcRequestDto request, CancellationToken cancellationToken)
    {
        var pc = await dbContext.Pcs.FirstOrDefaultAsync(existingPc => existingPc.Id == id, cancellationToken);

        if (pc is null)
        {
            return null;
        }

        ApplyRequest(pc, request);
        await dbContext.SaveChangesAsync(cancellationToken);

        return ToDto(pc);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var pc = await dbContext.Pcs.FirstOrDefaultAsync(existingPc => existingPc.Id == id, cancellationToken);

        if (pc is null)
        {
            return false;
        }

        dbContext.Pcs.Remove(pc);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static void ApplyRequest(Pc pc, PcRequestDto request)
    {
        pc.Name = request.Name!;
        pc.Weight = request.Weight!.Value;
        pc.Warranty = request.Warranty!.Value;
        pc.CreatedAt = request.CreatedAt!.Value;
        pc.Stock = request.Stock!.Value;
    }

    private static PcDto ToDto(Pc pc)
    {
        return new PcDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = RoundWeight(pc.Weight),
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    private static double RoundWeight(double weight)
    {
        return Math.Round(weight, 2);
    }
}

using ApbdCwiczenia5.DTOs;
using ApbdCwiczenia5.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApbdCwiczenia5.Controllers;

[ApiController]
[Route("api/pcs")]
public sealed class PcsController(IPcService pcService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PcDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await pcService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}/components")]
    public async Task<ActionResult<PcComponentsDto>> GetComponents(int id, CancellationToken cancellationToken)
    {
        var pc = await pcService.GetByIdWithComponentsAsync(id, cancellationToken);

        if (pc is null)
        {
            return NotFound();
        }

        return Ok(pc);
    }

    [HttpPost]
    public async Task<ActionResult<PcDto>> Create(PcRequestDto request, CancellationToken cancellationToken)
    {
        var pc = await pcService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetComponents), new { id = pc.Id }, pc);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PcDto>> Update(int id, PcRequestDto request, CancellationToken cancellationToken)
    {
        var pc = await pcService.UpdateAsync(id, request, cancellationToken);

        if (pc is null)
        {
            return NotFound();
        }

        return Ok(pc);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await pcService.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}

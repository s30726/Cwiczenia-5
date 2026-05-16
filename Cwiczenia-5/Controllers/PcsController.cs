using ComputerManagerAPI.DTOs.Requests;
using ComputerManagerAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComputerManagerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    // GET: api/pcs
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pcs = await _pcService.GetAllAsync();

        return Ok(pcs);
    }

    // GET: api/pcs/{id}/components
    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetComponents(int id)
    {
        var components = await _pcService.GetComponentsAsync(id);

        if (components is null)
        {
            return NotFound();
        }

        return Ok(components);
    }

    // POST: api/pcs
    [HttpPost]
    public async Task<IActionResult> Create(CreatePcRequestDto dto)
    {
        var createdPc = await _pcService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetAll),
            new { id = createdPc.Id },
            createdPc
        );
    }

    // PUT: api/pcs/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdatePcRequestDto dto)
    {
        var updated = await _pcService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound();
        }

        return Ok();
    }

    // DELETE: api/pcs/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
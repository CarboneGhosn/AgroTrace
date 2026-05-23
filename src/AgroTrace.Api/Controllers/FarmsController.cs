using AgroTrace.Application.DTOs;
using AgroTrace.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgroTrace.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FarmsController : ControllerBase
{
    private readonly IFarmService _farmService;

    public FarmsController(IFarmService farmService)
    {
        _farmService = farmService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var farms = _farmService.GetAll();
        return Ok(farms);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var farm = _farmService.GetById(id);

        if (farm is null)
            return NotFound("Farm not found.");

        return Ok(farm);
    }

    [HttpPost]
    public IActionResult Create(CreateFarmDto dto)
    {
        var farm = _farmService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = farm.Id }, farm);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var deleted = _farmService.Delete(id);

        if (!deleted)
            return NotFound("Farm not found.");

        return NoContent();
    }
}
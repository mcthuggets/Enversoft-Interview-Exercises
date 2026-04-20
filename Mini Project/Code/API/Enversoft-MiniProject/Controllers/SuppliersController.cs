using Enversoft_MiniProject.Models.DTOs;
using Enversoft_MiniProject.Services;
using Microsoft.AspNetCore.Mvc;

namespace Enversoft_MiniProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [HttpPost]
    public async Task<ActionResult<SupplierDto>> AddSupplier([FromBody] CreateSupplierDto createSupplierDto)
    {
        var result = await _supplierService.AddSupplierAsync(createSupplierDto);
        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<SupplierDto>>> SearchSuppliers([FromQuery] string name)
    {
        var results = await _supplierService.SearchSuppliersByNameAsync(name);
        return Ok(results);
    }
}

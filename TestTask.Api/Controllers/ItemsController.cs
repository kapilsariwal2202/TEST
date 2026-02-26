using Microsoft.AspNetCore.Mvc;
using TestTask.Api.Models;
using TestTask.Api.Services;

namespace TestTask.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly IItemDataService _svc;

    public ItemsController(IItemDataService svc) => _svc = svc;

    [HttpPost("search")]
    public IActionResult Search([FromBody] SearchCriteriaDto c) => Ok(_svc.Search(c ?? new SearchCriteriaDto()).ToList());

    [HttpGet("{id:int}")]
    public IActionResult Get(int id)
    {
        var item = _svc.GetById(id);
        return item == null ? NotFound() : Ok(item);
    }
}

using FeriDockerCI.Models;
using Microsoft.AspNetCore.Mvc;

namespace FeriDockerCI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private static readonly List<ApiItem> Items = new()
    {
        new ApiItem { Id = 1, Name = "Prvi element", Description = "Testni element" }
    };

    [HttpGet]
    public ActionResult<IEnumerable<ApiItem>> GetAll() => Ok(Items);

    [HttpGet("{id}")]
    public ActionResult<ApiItem> GetById(int id)
    {
        var item = Items.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public ActionResult<ApiItem> Create(ApiItem item)
    {
        item.Id = Items.Count == 0 ? 1 : Items.Max(x => x.Id) + 1;
        Items.Add(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, ApiItem updatedItem)
    {
        var item = Items.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();

        item.Name = updatedItem.Name;
        item.Description = updatedItem.Description;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var item = Items.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();

        Items.Remove(item);
        return NoContent();
    }
}

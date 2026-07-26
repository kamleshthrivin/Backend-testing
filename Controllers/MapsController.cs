using Microsoft.AspNetCore.Mvc;
using robot_controller_api.Persistence;

namespace robot_controller_api.Controllers;

[ApiController]
[Route("api/maps")]
public class MapsController : ControllerBase
{
    [HttpGet]
    public IEnumerable<Map> GetAllMaps()
    {
        return MapDataAccess.GetMaps();
    }

    [HttpGet("{id}")]
    public IActionResult GetMapById(int id)
    {
        var map = MapDataAccess.GetMapById(id);

        if (map == null)
        {
            return NotFound();
        }

        return Ok(map);
    }

    [HttpPost]
    public IActionResult AddMap(Map map)
    {
        var newMap = MapDataAccess.AddMap(map);
        return CreatedAtAction(nameof(GetMapById), new { id = newMap.Id }, newMap);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateMap(int id, Map map)
    {
        var existingMap = MapDataAccess.GetMapById(id);

        if (existingMap == null)
        {
            return NotFound();
        }

        MapDataAccess.UpdateMap(id, map);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteMap(int id)
    {
        var existingMap = MapDataAccess.GetMapById(id);

        if (existingMap == null)
        {
            return NotFound();
        }

        MapDataAccess.DeleteMap(id);
        return NoContent();
    }
}
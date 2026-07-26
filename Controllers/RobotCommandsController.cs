using Microsoft.AspNetCore.Mvc;
using robot_controller_api.Persistence;

namespace robot_controller_api.Controllers;

[ApiController]
[Route("api/robot-commands")]
public class RobotCommandsController : ControllerBase
{
    [HttpGet]
    public IEnumerable<RobotCommand> GetAllRobotCommands()
    {
        return RobotCommandDataAccess.GetRobotCommands();
    }

    [HttpGet("{id}")]
    public IActionResult GetRobotCommandById(int id)
    {
        var command = RobotCommandDataAccess.GetRobotCommandById(id);

        if (command == null)
        {
            return NotFound();
        }

        return Ok(command);
    }

    [HttpPost]
    public IActionResult AddRobotCommand(RobotCommand command)
    {
        var newCommand = RobotCommandDataAccess.AddRobotCommand(command);
        return CreatedAtAction(nameof(GetRobotCommandById), new { id = newCommand.Id }, newCommand);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateRobotCommand(int id, RobotCommand command)
    {
        var existingCommand = RobotCommandDataAccess.GetRobotCommandById(id);

        if (existingCommand == null)
        {
            return NotFound();
        }

        RobotCommandDataAccess.UpdateRobotCommand(id, command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteRobotCommand(int id)
    {
        var existingCommand = RobotCommandDataAccess.GetRobotCommandById(id);

        if (existingCommand == null)
        {
            return NotFound();
        }

        RobotCommandDataAccess.DeleteRobotCommand(id);
        return NoContent();
    }
}
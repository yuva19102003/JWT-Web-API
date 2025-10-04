using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class DataController : ControllerBase
{
    [Authorize(Roles = "admin")]
    [HttpGet("admindata")]
    public IActionResult AdminData() =>
        Ok(new { message = "Admin-only data accessed." });

    [Authorize(Roles = "user")]
    [HttpGet("userdata")]
    public IActionResult UserData() =>
        Ok(new { message = "User-only data accessed." });

    [Authorize]
    [HttpGet("generaldata")]
    public IActionResult GeneralData() =>
        Ok(new { message = "General data accessible to all authenticated users." });
}

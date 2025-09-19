using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly DataContext _context;

    public DashboardController(DataContext context)
    {
        _context = context;
    }

    [HttpGet("users")]
    [Authorize(Roles = "Admin")] // <-- กำหนดให้เฉพาะ Role "Admin" เข้าถึงได้
    public IActionResult GetAllUsers()
    {
        var users = _context.Users.Select(u => new { u.Id, u.Username, u.Role }).ToList();
        return Ok(users);
    }
}
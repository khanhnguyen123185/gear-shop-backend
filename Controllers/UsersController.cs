using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace backend.Controllers;

public class UserUpdateDto
{
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
}

[ApiController]
[Route("api/[controller]")]
[Authorize] // Bắt buộc đăng nhập
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    // Lấy thông tin cá nhân
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString)) return Unauthorized();
        
        var user = await _context.Users.FindAsync(int.Parse(userIdString));
        if (user == null) return NotFound();

        return Ok(new
        {
            user.Id,
            user.Username,
            user.FullName,
            user.Phone,
            user.Address,
            user.Email,
            user.Role
        });
    }

    // Cập nhật thông tin cá nhân
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(UserUpdateDto request)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

        var user = await _context.Users.FindAsync(int.Parse(userIdString));
        if (user == null) return NotFound();

        user.FullName = request.FullName;
        user.Phone = request.Phone;
        user.Address = request.Address;
        user.Email = request.Email;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Cập nhật thông tin thành công!" });
    }
}
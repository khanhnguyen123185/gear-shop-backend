using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using backend.Data;
using backend.Models;

namespace backend.Controllers;

// Class hứng dữ liệu từ React gửi lên
public class AuthDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthDto request)
    {
        // 1. Kiểm tra username đã tồn tại chưa
        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            return BadRequest("Tên đăng nhập đã tồn tại.");

        // 2. Mã hóa mật khẩu bằng BCrypt
        string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            Username = request.Username,
            PasswordHash = passwordHash,
            Role = "Customer"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Đăng ký thành công!" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthDto request)
    {
        // 1. Tìm user
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        
        // 2. Kiểm tra mật khẩu
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized("Sai tên đăng nhập hoặc mật khẩu.");

        // 3. Tạo Token (Thẻ bài)
        var token = CreateToken(user);
        
        return Ok(new
        {
            message = "Đăng nhập thành công!",
            token = token,
            user = new { id = user.Id, username = user.Username, role = user.Role }
        });
    }

    // Hàm phụ tạo JWT Token
    private string CreateToken(User user)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Chuoi_Bi_Mat_Sieu_Cap_Cua_Ban_123456789"));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
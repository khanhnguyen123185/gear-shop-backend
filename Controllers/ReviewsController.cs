using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace backend.Controllers;

public class ReviewCreateDto
{
    public int ProductId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReviewsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/reviews/product/5 (Lấy đánh giá của 1 sản phẩm)
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetReviewsByProduct(int productId)
    {
        var reviews = await _context.Reviews
            .Include(r => r.User) // Lấy kèm tên người đánh giá
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new {
                r.Id,
                r.Rating,
                r.Comment,
                r.CreatedAt,
                Username = r.User != null ? r.User.Username : "Ẩn danh"
            })
            .ToListAsync();

        return Ok(reviews);
    }

    // POST: api/reviews (Thêm đánh giá mới - Yêu cầu đăng nhập)
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddReview(ReviewCreateDto request)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString)) return Unauthorized();
        int userId = int.Parse(userIdString);

        // Kiểm tra xem user này đã đánh giá sản phẩm này chưa (mỗi người chỉ đánh giá 1 lần)
        var existingReview = await _context.Reviews
            .FirstOrDefaultAsync(r => r.ProductId == request.ProductId && r.UserId == userId);
        
        if (existingReview != null)
        {
            return BadRequest("Bạn đã đánh giá sản phẩm này rồi.");
        }

        var review = new Review
        {
            ProductId = request.ProductId,
            UserId = userId,
            Rating = request.Rating,
            Comment = request.Comment
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Cảm ơn bạn đã đánh giá sản phẩm!" });
    }
}
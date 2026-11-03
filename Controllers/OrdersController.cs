using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Authorization; // Thêm thư viện bảo mật
using System.Security.Claims; // Thêm thư viện đọc Token

namespace backend.Controllers;

// Tạo class hứng dữ liệu từ React gửi lên (Đã thêm thông tin giao hàng)
public class OrderCreateDto
{
    public int UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] OrderCreateDto request)
    {
        if (request.Items == null || request.Items.Count == 0)
            return BadRequest("Giỏ hàng trống.");

        // 1. Tạo hóa đơn mới (Đã map thêm thông tin khách hàng)
        var order = new Order
        {
            UserId = request.UserId,
            CustomerName = request.CustomerName,
            Phone = request.Phone,
            Address = request.Address,
            PaymentMethod = request.PaymentMethod,
            OrderDate = DateTime.Now,
            Status = "Pending"
        };

        decimal totalAmount = 0;

        // 2. Duyệt qua từng món hàng trong giỏ
        foreach (var item in request.Items)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product != null)
            {
                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price // Lưu lại giá tại thời điểm mua
                };
                
                totalAmount += (product.Price * item.Quantity);
                order.OrderItems.Add(orderItem);
            }
        }

        order.TotalAmount = totalAmount;

        // 3. Lưu vào Database
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Đặt hàng thành công!", orderId = order.Id });
    }

    // --- API MỚI THÊM VÀO: LẤY LỊCH SỬ ĐƠN HÀNG ---
    [HttpGet("my-orders")]
    [Authorize] // Bắt buộc phải có Token hợp lệ mới được gọi API này
    public async Task<IActionResult> GetMyOrders()
    {
        // 1. Lấy UserId từ trong Token (Thẻ bài) mà React gửi lên
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString)) return Unauthorized();
        
        int userId = int.Parse(userIdString);

        // 2. Truy vấn Database lấy đơn hàng của user này, kèm theo chi tiết sản phẩm
        var orders = await _context.Orders
            .Include(o => o.OrderItems) // Lấy các món đồ trong đơn
            .ThenInclude(oi => oi.Product) // Lấy thông tin chi tiết của món đồ đó (để lấy ảnh, tên)
            .Where(o => o.UserId == userId) // Chỉ lấy đơn của user này
            .OrderByDescending(o => o.OrderDate) // Đơn mới nhất xếp trên
            .ToListAsync();

        return Ok(orders);
    }
}
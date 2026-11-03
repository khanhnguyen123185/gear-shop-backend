using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")] // Đường dẫn sẽ là /api/products
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // 1. GET: api/products (Lấy toàn bộ sản phẩm)
    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _context.Products.ToListAsync();
        return Ok(products); 
    }

    // 2. GET: api/products/5 (Lấy chi tiết 1 sản phẩm theo ID)
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        // Tìm sản phẩm trong Database theo ID
        var product = await _context.Products.FindAsync(id);
        
        // Nếu không tìm thấy thì trả về lỗi 404
        if (product == null)
        {
            return NotFound("Không tìm thấy sản phẩm này.");
        }
        
        // Nếu tìm thấy thì trả về dữ liệu JSON
        return Ok(product);
    }
}
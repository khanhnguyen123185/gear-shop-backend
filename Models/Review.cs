using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace backend.Models;

public class Review
{
    public int Id { get; set; }
    
    public int ProductId { get; set; }
    [JsonIgnore] // Tránh lỗi vòng lặp khi trả JSON
    public Product? Product { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; } // Lấy tên user để hiển thị

    public int Rating { get; set; } // 1 đến 5 sao
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
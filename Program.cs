using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// 1. Thêm dịch vụ Controller để tạo REST API
builder.Services.AddControllers();

// (Tùy chọn) Giữ lại OpenAPI để test API trên trình duyệt
builder.Services.AddOpenApi();

// 2. Cấu hình kết nối Database SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=shop.db"));

// 3. Cấu hình CORS (Cho phép React ở cổng khác gọi vào API này)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// --- 4. CẤU HÌNH JWT AUTHENTICATION ---
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes("Chuoi_Bi_Mat_Sieu_Cap_Cua_Ban_123456789"))
        };
    });
// -----------------------------------

// [THÊM MỚI] Cấu hình Port linh hoạt cho Render
var port = Environment.GetEnvironmentVariable("PORT") ?? "5042";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

// 5. Cấu hình Pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Kích hoạt xác thực và phân quyền (Phải đặt trước UseCors và MapControllers)
app.UseAuthentication();
app.UseAuthorization();

app.UseCors("AllowAll");
app.MapControllers();

// 6. --- BƠM DỮ LIỆU MẪU (SEED DATA) ---
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // [THÊM MỚI] Tự động tạo Database nếu chưa có khi vừa deploy lên Render
    context.Database.Migrate();

    // TẠO USER MẶC ĐỊNH (Để test chức năng đặt hàng)
    if (!context.Users.Any())
    {
        var defaultUser = new User { Id = 1, Username = "guest", PasswordHash = "123", Role = "Customer" };
        context.Users.Add(defaultUser);
        context.SaveChanges();
    }

    // Tạo Danh mục và Sản phẩm (15 SẢN PHẨM)
    if (!context.Categories.Any())
    {
        var catLaptop = new Category { Name = "Laptop" };
        var catPC = new Category { Name = "PC Gaming" };
        var catAcc = new Category { Name = "Phụ kiện" };
        
        context.Categories.AddRange(catLaptop, catPC, catAcc);
        context.SaveChanges();

        var products = new List<Product>
        {
            // --- 5 SẢN PHẨM CŨ ---
            new Product { 
                Name = "Laptop ASUS ROG Strix G15", 
                Description = "Intel Core i7, RTX 3060", 
                Price = 25000000, 
                ImageUrl = "https://images.unsplash.com/photo-1593642632823-8f785ba67e45?q=80&w=600&auto=format&fit=crop", 
                Stock = 10, 
                CategoryId = catLaptop.Id,
                Specifications = "CPU: Intel Core i7-12700H\nRAM: 16GB DDR5\nỔ cứng: 512GB SSD\nVGA: RTX 3060 6GB\nMàn hình: 15.6 inch, 144Hz\nBàn phím: RGB" 
            },
            new Product { 
                Name = "Laptop Acer Nitro 5", 
                Description = "Intel Core i5, RTX 3050", 
                Price = 18900000, 
                ImageUrl = "https://images.unsplash.com/photo-1603302576837-37561b2e2302?q=80&w=600&auto=format&fit=crop", 
                Stock = 5, 
                CategoryId = catLaptop.Id,
                Specifications = "CPU: Intel Core i5-11400H\nRAM: 8GB DDR4\nỔ cứng: 512GB SSD\nVGA: RTX 3050 4GB\nMàn hình: 15.6 inch, 144Hz\nTản nhiệt: 2 quạt" 
            },
            new Product { 
                Name = "PC Gaming The Flash", 
                Description = "Ryzen 5 5600, RTX 4060", 
                Price = 22000000, 
                ImageUrl = "https://images.unsplash.com/photo-1587202372775-e229f172b9d7?q=80&w=600&auto=format&fit=crop", 
                Stock = 3, 
                CategoryId = catPC.Id,
                Specifications = "CPU: AMD Ryzen 5 5600\nMainboard: B550M\nRAM: 16GB DDR4 3200MHz\nVGA: RTX 4060 8GB\nỔ cứng: 500GB NVMe SSD\nNguồn: 650W 80 Plus" 
            },
            new Product { 
                Name = "Chuột Logitech G502 Hero", 
                Description = "Chuột gaming quốc dân", 
                Price = 890000, 
                ImageUrl = "https://images.unsplash.com/photo-1527814050087-3793815479db?q=80&w=600&auto=format&fit=crop", 
                Stock = 20, 
                CategoryId = catAcc.Id,
                Specifications = "Cảm biến: Hero 25K\nĐộ phân giải: 100 - 25.600 DPI\nNút bấm: 11 nút lập trình\nTrọng lượng: 114g (có thể thêm tạ)\nĐèn: RGB LIGHTSYNC" 
            },
            new Product { 
                Name = "Bàn phím cơ Akko 3068", 
                Description = "Phím cơ đỏ, layout 65%", 
                Price = 1200000, 
                ImageUrl = "https://images.unsplash.com/photo-1595225476474-87563907a212?q=80&w=600&auto=format&fit=crop", 
                Stock = 15, 
                CategoryId = catAcc.Id,
                Specifications = "Layout: 65% (68 phím)\nSwitch: Akko CS Red (Linear)\nKeycap: PBT Double-shot\nKết nối: Bluetooth 5.0 / Type-C\nPin: 1800mAh" 
            },

            // --- 10 SẢN PHẨM MỚI THÊM VÀO ---
            new Product { 
                Name = "Laptop MSI Katana 15", 
                Description = "Intel Core i7, RTX 4060", 
                Price = 26990000, 
                ImageUrl = "https://images.unsplash.com/photo-1611186871348-b1ce696e52c9?q=80&w=600&auto=format&fit=crop", 
                Stock = 8, 
                CategoryId = catLaptop.Id,
                Specifications = "CPU: Intel Core i7-13620H\nRAM: 16GB DDR5\nỔ cứng: 1TB SSD\nVGA: RTX 4060 8GB\nMàn hình: 15.6 inch, 144Hz" 
            },
            new Product { 
                Name = "Laptop Dell XPS 15", 
                Description = "Mỏng nhẹ, màn hình OLED", 
                Price = 45000000, 
                ImageUrl = "https://images.unsplash.com/photo-1593642702821-c8da6771f0c6?q=80&w=600&auto=format&fit=crop", 
                Stock = 2, 
                CategoryId = catLaptop.Id,
                Specifications = "CPU: Intel Core i7-13700H\nRAM: 32GB DDR5\nỔ cứng: 1TB SSD\nVGA: RTX 4050\nMàn hình: 15.6 inch 3.5K OLED" 
            },
            new Product { 
                Name = "PC Gaming Titan RTX 4080", 
                Description = "Cấu hình khủng, chiến mọi game", 
                Price = 55000000, 
                ImageUrl = "https://images.unsplash.com/photo-1593640408182-31c70c8268f5?q=80&w=600&auto=format&fit=crop", 
                Stock = 2, 
                CategoryId = catPC.Id,
                Specifications = "CPU: Intel Core i9-13900K\nMainboard: Z790\nRAM: 32GB DDR5\nVGA: RTX 4080 16GB\nTản nhiệt: Nước AIO 360mm" 
            },
            new Product { 
                Name = "PC Gaming Mini ITX", 
                Description = "Nhỏ gọn, mạnh mẽ", 
                Price = 35000000, 
                ImageUrl = "https://images.unsplash.com/photo-1555680202-c86f0e12f086?q=80&w=600&auto=format&fit=crop", 
                Stock = 4, 
                CategoryId = catPC.Id,
                Specifications = "CPU: AMD Ryzen 7 7800X3D\nMainboard: B650I\nRAM: 16GB DDR5\nVGA: RTX 4070 12GB\nCase: ITX Nhôm" 
            },
            new Product { 
                Name = "Tai nghe HyperX Cloud II", 
                Description = "Âm thanh vòm 7.1", 
                Price = 1990000, 
                ImageUrl = "https://images.unsplash.com/photo-1618366712010-f4ae9c647dcb?q=80&w=600&auto=format&fit=crop", 
                Stock = 30, 
                CategoryId = catAcc.Id,
                Specifications = "Driver: 53mm\nÂm thanh: Virtual 7.1\nMicro: Khử ồn\nKết nối: USB / 3.5mm\nKhung: Nhôm bền bỉ" 
            },
            new Product { 
                Name = "Màn hình ASUS TUF 24 inch", 
                Description = "165Hz, 1ms", 
                Price = 3890000, 
                ImageUrl = "https://images.unsplash.com/photo-1527443195645-1133f7f28990?q=80&w=600&auto=format&fit=crop", 
                Stock = 12, 
                CategoryId = catAcc.Id,
                Specifications = "Kích thước: 24 inch\nTấm nền: IPS\nTần số: 165Hz\nĐộ phân giải: 1920x1080\nChống xé hình: FreeSync Premium" 
            },
            new Product { 
                Name = "Ghế công thái học Sihoo M57", 
                Description = "Bảo vệ cột sống", 
                Price = 4500000, 
                ImageUrl = "https://images.unsplash.com/photo-1505843490538-5133c6c7d0e1?q=80&w=600&auto=format&fit=crop", 
                Stock = 7, 
                CategoryId = catAcc.Id,
                Specifications = "Chất liệu: Lưới thoáng khí\nTựa lưng: Công thái học\nTay vịn: 3D\nChịu tải: 150kg" 
            },
            new Product { 
                Name = "Bàn phím cơ Keychron K8 Pro", 
                Description = "Layout TKL, Bluetooth", 
                Price = 2500000, 
                ImageUrl = "https://images.unsplash.com/photo-1618384887929-16ec33fab9ef?q=80&w=600&auto=format&fit=crop", 
                Stock = 15, 
                CategoryId = catAcc.Id,
                Specifications = "Layout: TKL (87 phím)\nKết nối: Bluetooth / Type-C\nSwitch: Gateron Pro Brown\nVỏ: Nhôm\nHỗ trợ: Mac / Windows" 
            },
            new Product { 
                Name = "Chuột Razer DeathAdder V3", 
                Description = "Siêu nhẹ, eSports", 
                Price = 1590000, 
                ImageUrl = "https://images.unsplash.com/photo-1615663245857-ac93bb7c39e7?q=80&w=600&auto=format&fit=crop", 
                Stock = 25, 
                CategoryId = catAcc.Id,
                Specifications = "Cảm biến: Focus Pro 30K\nTrọng lượng: 59g\nSwitch: Quang học Gen-3\nKết nối: Có dây Type-C" 
            },
            new Product { 
                Name = "Lót chuột Logitech G840", 
                Description = "Lót chuột cỡ lớn", 
                Price = 590000, 
                ImageUrl = "https://images.unsplash.com/photo-1616422285623-12f378bea7d5?q=80&w=600&auto=format&fit=crop", 
                Stock = 40, 
                CategoryId = catAcc.Id,
                Specifications = "Kích thước: 900 x 400 x 3 mm\nBề mặt: Vải mịn\nĐế: Cao su chống trượt" 
            }
        };

        context.Products.AddRange(products);
        context.SaveChanges();
    }
}
// ------------------------------------

app.Run();
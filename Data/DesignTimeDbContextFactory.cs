using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace backend.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        // Sử dụng chuỗi kết nối giống như trong Program.cs
        optionsBuilder.UseSqlite("Data Source=shop.db");

        return new AppDbContext(optionsBuilder.Options);
    }
}
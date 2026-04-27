using MyApp.Data;
using Microsoft.EntityFrameworkCore;

namespace MyApp.Services;

public class DiscountService
{
    private readonly AppDbContext _context;

    public DiscountService(AppDbContext context)
    {
        _context = context;
    }

    public async Task UpdateDiscountsAsync()
    {
        var now = DateTime.UtcNow;

        var products = await _context.Products.ToListAsync();

        foreach (var product in products)
        {
            if (product.DiscountStart.HasValue && product.DiscountEnd.HasValue)
            {
                if (now >= product.DiscountStart && now <= product.DiscountEnd)
                {
                    product.IsDiscountActive = true;
                }
                else
                {
                    product.IsDiscountActive = false;
                }
            }
            else
            {
                product.IsDiscountActive = false;
            }
        }

        await _context.SaveChangesAsync();
    }
}
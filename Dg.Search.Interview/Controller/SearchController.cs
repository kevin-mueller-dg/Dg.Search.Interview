using System.Text.Json;
using Dg.Search.Interview.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dg.Search.Interview.Controller;

[ApiController]
[Route("search")]
public class SearchController(SearchDbContext searchDbContext)
{
    [HttpPost("search-products")]
    public async Task<ActionResult<IReadOnlyCollection<string>>> SearchAsync(
        [FromBody] SearchInput searchInput,
        CancellationToken cancellationToken
    )
    {
        return await searchDbContext.Products.Select(p => p.Name).ToListAsync(cancellationToken);
    }

    [HttpGet("import")]
    public async Task ImportAsync(CancellationToken cancellationToken)
    {
        var json = await File.ReadAllTextAsync("Data/products.json", cancellationToken);
        var products = JsonSerializer.Deserialize<IReadOnlyCollection<Product>>(
            json,
            JsonSerializerOptions.Web
        );
        if (products == null)
        {
            return;
        }

        searchDbContext.Products.AddRange(products);
        await searchDbContext.SaveChangesAsync(cancellationToken);
    }
}

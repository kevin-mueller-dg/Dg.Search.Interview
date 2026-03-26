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
    public async Task<ActionResult<Tuple<string[], string[]>>> SearchAsync([FromQuery] string search,
        [FromQuery] string propertyId, [FromQuery] string propertyValueId, [FromBody] object body,
        CancellationToken cancellationToken
    )
    {
        var products = await searchDbContext.Products
            .Where(p => p.Name.ToLower().Contains(search.ToLower()) && p.Properties.Any(a =>
                a.Id == int.Parse(propertyId) && a.Value.Id == int.Parse(propertyValueId)))
            .ToListAsync(cancellationToken);

        var properties = products.SelectMany(p => p.Properties).GroupBy(p => p.Id);

        return new Tuple<string[], string[]>(products.Select(p => p.Name).ToArray(),
            properties.Select(p =>
                    $"{p.First().Name}: {string.Join(",", p.Select(s => s.Value).GroupBy(g => g.Id).Select(s => s.First().Title + " - " + s.Count()))}")
                .ToArray());

        // return .Select(p => p.Name).ToListAsync(cancellationToken);
    }

    [HttpGet("import")]
    public async Task ImportAsync(CancellationToken cancellationToken)
    {
        var json = await File.ReadAllTextAsync("Data/products.json", cancellationToken);
        var products = JsonSerializer.Deserialize<IReadOnlyCollection<Product>>(
            json,
            JsonSerializerOptions.Web
        );
        if (products == null) return;

        searchDbContext.Products.AddRange(products);
        await searchDbContext.SaveChangesAsync(cancellationToken);
    }
}
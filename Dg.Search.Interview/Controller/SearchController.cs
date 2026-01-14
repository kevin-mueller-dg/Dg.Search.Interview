using System.Text.Json;
using Dg.Search.Interview.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dg.Search.Interview.Controller;

[ApiController]
[Route("search")]
public class SearchController(SearchDbContext searchDbContext)
{
    [HttpGet("search-products")]
    public async Task<ActionResult<SearchResult>> SearchAsync(
        string query,
        CancellationToken cancellationToken
    )
    {
        var products = await searchDbContext
            .Products.Where(p => p.Name.Contains(query))
            .ToListAsync(cancellationToken);

        var allMatchingProperties = products.SelectMany(p => p.Properties);

        var filters = new List<Filter>();
        foreach (var filterGroup in allMatchingProperties.GroupBy(x => x.Id))
        {
            var filterTitle = filterGroup.First().Name;
            var options = filterGroup.Select(x => x.Value);

            var groupedOptions = options.GroupBy(o => o.Id);

            filters.Add(
                new Filter(
                    filterGroup.Key,
                    filterTitle,
                    groupedOptions
                        .Select(o => new FilterOption(o.Key, o.First().Title, o.Count()))
                        .ToArray()
                )
            );
        }

        return new SearchResult(products.Select(p => p.Name).ToArray(), filters);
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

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
    public async Task<ActionResult<SearchResult>> SearchAsync(
        [FromBody] SearchInput searchInput,
        CancellationToken cancellationToken
    )
    {
        var query = searchInput.Query.ToLowerInvariant();

        var productQuery = searchDbContext.Products.Where(p => p.SearchableName.Contains(query));

        productQuery = WithFilterQuery(searchInput, productQuery);

        var products = await productQuery.ToListAsync(cancellationToken);

        var filters = AggregateFilters(products);

        return new SearchResult(products.Select(p => p.Name).ToArray(), filters);
    }

    private static IQueryable<Product> WithFilterQuery(
        SearchInput searchInput,
        IQueryable<Product> productQuery
    )
    {
        foreach (var filterInput in searchInput.FilterSelection)
        {
            productQuery = productQuery.Where(x =>
                x.Properties.Any(p =>
                    p.Id == filterInput.FilterId && filterInput.OptionIds.Contains(p.Value.Id)
                )
            );
        }

        return productQuery;
    }

    private static List<Filter> AggregateFilters(List<Product> products)
    {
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

        return filters;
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

        foreach (var product in products)
        {
            product.SearchableName =
                $"{product.Brand.Name.ToLowerInvariant()} {product.Name.ToLowerInvariant()}";

            // this is very ugly.
            // the nicer solution would be to deserialize into a separate object (which is 1-1 the json structure) and then map that to the DB model.
            // however, I am lazy
            foreach (var productProperty in product.Properties)
            {
                productProperty.Id = productProperty.JsonId.ToString();
            }
            product.Properties.Add(
                new Property
                {
                    Id = "brand",
                    Name = "Brand",
                    Value = new Value { Id = product.Brand.Id, Title = product.Brand.Name },
                }
            );
        }

        searchDbContext.Products.AddRange(products);
        await searchDbContext.SaveChangesAsync(cancellationToken);
    }
}

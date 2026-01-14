using Dg.Search.Interview.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dg.Search.Interview.Controller;

[ApiController]
[Route("search")]
public class SearchController(SearchDbContext searchDbContext)
{
    [HttpGet("search-products")]
    public async Task<ActionResult<List<Product>>> SearchAsync(
        string query,
        CancellationToken cancellationToken
    )
    {
        return await searchDbContext.Products.ToListAsync(cancellationToken);
    }
}

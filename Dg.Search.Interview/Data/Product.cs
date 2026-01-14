using System.ComponentModel.DataAnnotations;

namespace Dg.Search.Interview.Data;

public class Product
{
    public int Id { get; init; }

    [MaxLength(50)]
    public required string Name { get; init; }
}

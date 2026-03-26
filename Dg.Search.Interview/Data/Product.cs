using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Dg.Search.Interview.Data;

public class Product
{
    public int Id { get; init; }

    [MaxLength(50)]
    public required string Name { get; init; }
    
    public required Brand Brand { get; init; }
    
    public required Collection<Property> Properties { get; init; }
}

public class Brand
{
    public int Id { get; init; }
    [MaxLength(50)]
    public required string Name { get; init; }
    
    public Collection<Product>? Products { get; init; }
}

public class Property
{
    public int Id { get; init; }
    [MaxLength(50)]
    public required string Name { get; init; }
    [JsonPropertyName("value")]
    public required PropertyValue PropertyValue { get; init; }
    public Collection<Product>? Products { get; init; }
}

public class PropertyValue
{
    public int Id { get; init; }
    [MaxLength(50)]
    public required string Title { get; init; }
}


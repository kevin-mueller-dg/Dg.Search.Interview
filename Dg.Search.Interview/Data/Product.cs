using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Dg.Search.Interview.Data;

public class Product
{
    public int Id { get; init; }

    [MaxLength(50)]
    public string Name { get; init; } = string.Empty;

    [MaxLength(100)]
    public string SearchableName { get; set; } = string.Empty;

    public Brand Brand { get; init; } = new();

    public List<Property> Properties { get; init; } = [];
}

public class Brand
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}

public class Property
{
    [JsonPropertyName("Id")]
    [NotMapped]
    public int JsonId { get; set; }

    [MaxLength(20)]
    [JsonIgnore]
    public string Id { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public Value Value { get; set; } = new();
}

public class Value
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string Title { get; set; } = string.Empty;
}

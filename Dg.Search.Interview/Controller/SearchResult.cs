namespace Dg.Search.Interview.Controller;

public record SearchResult(
    IReadOnlyCollection<string> ProductNames,
    IReadOnlyCollection<Filter> Filters
);

public record Filter(string Identifier, string Title, IReadOnlyCollection<FilterOption> Options);

public record FilterOption(int Identifier, string Title, int ProductCount);

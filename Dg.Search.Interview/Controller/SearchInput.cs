namespace Dg.Search.Interview.Controller;

public record SearchInput(string Query, IReadOnlyCollection<FilterInput> FilterSelection);

public record FilterInput(string FilterId, IReadOnlyCollection<int> OptionIds);

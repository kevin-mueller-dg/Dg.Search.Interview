namespace Dg.Search.Interview.Controller;

public record SearchInput(string Query, IReadOnlyCollection<FilterInput> FilterSelection);

public record FilterInput(int FilterId, IReadOnlyCollection<int> OptionIds);

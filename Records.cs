using System.Collections.Immutable;

public record Student(string Name, ImmutableDictionary<string, int> Scores);

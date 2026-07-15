using System.Collections.Immutable;
// namepsace Final;

public record Student(string Name, ImmutableDictionary<string, int> Scores);

namespace Data.Persistence;

public sealed class DataConstraintException(ConstraintKind kind, string constraintName, Exception innerException)
    : Exception($"Naruszenie ograniczenia {constraintName}.", innerException)
{
    public ConstraintKind Kind { get; } = kind;

    public string ConstraintName { get; } = constraintName;
}

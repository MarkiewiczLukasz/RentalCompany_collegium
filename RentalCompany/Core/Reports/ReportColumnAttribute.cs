namespace Core.Reports;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class ReportColumnAttribute(string header, int order) : Attribute
{
    public string Header { get; } = header;

    public int Order { get; } = order;
}

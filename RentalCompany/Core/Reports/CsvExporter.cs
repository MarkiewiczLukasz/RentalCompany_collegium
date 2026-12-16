using System.Globalization;
using System.Reflection;
using System.Text;

namespace Core.Reports;

internal static class CsvExporter<T> where T : class
{
    private const string Separator = ";";

    public static string Export(IEnumerable<T> rows)
    {
        var columns = GetColumns();
        var csv = new StringBuilder();

        var headers = new List<string>();
        foreach (var column in columns)
        {
            headers.Add(Escape(column.Attribute.Header));
        }

        csv.AppendLine(string.Join(Separator, headers));

        foreach (var row in rows)
        {
            var values = new List<string>();
            foreach (var column in columns)
            {
                values.Add(Escape(column.Property.GetValue(row)));
            }

            csv.AppendLine(string.Join(Separator, values));
        }

        return csv.ToString();
    }

    private static List<(PropertyInfo Property, ReportColumnAttribute Attribute)> GetColumns()
    {
        var columns = new List<(PropertyInfo Property, ReportColumnAttribute Attribute)>();
        foreach (var property in typeof(T).GetProperties())
        {
            var attribute = property.GetCustomAttribute<ReportColumnAttribute>();
            if (attribute is not null)
            {
                columns.Add((property, attribute));
            }
        }

        columns.Sort((first, second) => first.Attribute.Order.CompareTo(second.Attribute.Order));
        return columns;
    }

    private static string Escape(object? value)
    {
        var text = Convert.ToString(value, CultureInfo.GetCultureInfo("pl-PL")) ?? string.Empty;

        if (text.StartsWith('=') || text.StartsWith('+') || text.StartsWith('-') || text.StartsWith('@'))
        {
            text = "'" + text;
        }

        if (text.Contains(';') || text.Contains('"') || text.Contains('\n') || text.Contains('\r'))
        {
            text = "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        return text;
    }
}

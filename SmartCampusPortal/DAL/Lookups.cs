namespace SmartCampusPortal.DAL;

public static class Lookups
{
    public static readonly string[] ServiceTypes =
        { "IT Support", "Maintenance", "Library", "Transport", "Hostel", "Other" };

    public static readonly string[] Priorities = { "Low", "Medium", "High" };

    public static readonly string[] Statuses =
        { "Pending", "In Progress", "Completed" };

    public static string? Match(IEnumerable<string> values, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        return values.FirstOrDefault(x =>
            string.Equals(x, value.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}

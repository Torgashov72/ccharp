namespace RaceLog;

public static class RaceQuery
{
    public static List<RaceResult> Apply(List<RaceResult> all, string text, string track)
    {
        var query = all.AsEnumerable();
        var trimmed = (text ?? "").Trim();
        if (!string.IsNullOrEmpty(trimmed))
        {
            query = query.Where(r => r.Driver.Contains(trimmed, StringComparison.OrdinalIgnoreCase));
        }
        if (!string.IsNullOrEmpty(track) && track != "Все трассы")
        {
            query = query.Where(r => r.Track == track);
        }
        return query.OrderBy(r => r.Id).ToList();
    }
}

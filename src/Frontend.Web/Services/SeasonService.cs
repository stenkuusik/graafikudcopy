namespace Frontend.Web.Services;

public sealed class Season
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    public string Type { get; set; } = "low"; // "low" | "high" | "custom"
    public List<int> Months { get; set; } = [];
}

public sealed class SeasonService
{
    private readonly List<Season> _seasons = [];

    public IReadOnlyList<Season> Seasons => _seasons;

    public event Action? OnChange;

    public void Add(Season s)
    {
        _seasons.Add(s);
        OnChange?.Invoke();
    }

    public void Update(Season s)
    {
        var idx = _seasons.FindIndex(x => x.Id == s.Id);
        if (idx >= 0)
        {
            _seasons[idx] = s;
            OnChange?.Invoke();
        }
    }

    public void Remove(string id)
    {
        _seasons.RemoveAll(s => s.Id == id);
        OnChange?.Invoke();
    }

    public Season? ActiveFor(int month) =>
        _seasons.FirstOrDefault(s => s.Months.Contains(month));

    public static (string Bg, string Border, string Text, string Label) ColorsFor(string type) => type switch
    {
        "low"    => ("hsl(196 60% 92%)", "hsl(196 50% 60%)", "hsl(196 50% 28%)", "Low season"),
        "high"   => ("hsl(8 65% 92%)",   "hsl(8 65% 60%)",   "hsl(8 60% 32%)",   "High season"),
        _        => ("hsl(275 50% 92%)", "hsl(275 50% 65%)", "hsl(275 45% 32%)", "Custom"),
    };
}

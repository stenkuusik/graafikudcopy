namespace Frontend.Web.Utilities;

public static class EstonianHolidays
{
    // Fixed-date public holidays
    private static readonly (int Month, int Day, string Name)[] Fixed =
    [
        (1,  1,  "New Year's Day"),
        (2,  24, "Independence Day"),
        (5,  1,  "Spring Day"),
        (6,  23, "Victory Day"),
        (6,  24, "Midsummer Day"),
        (8,  20, "Day of Restoration of Independence"),
        (12, 24, "Christmas Eve"),
        (12, 25, "Christmas Day"),
        (12, 26, "Second Day of Christmas"),
    ];

    // Shortened workdays (TLS § 53): 3 hours shorter on the working day before
    // New Year, Independence Day, Victory Day, Christmas Eve.
    private static readonly (int Month, int Day, string Name)[] Shortened =
    [
        (12, 31, "Shortened workday (before New Year's Day)"),
        (2,  23, "Shortened workday (before Independence Day)"),
        (6,  22, "Shortened workday (before Victory Day)"),
        (12, 23, "Shortened workday (before Christmas Eve)"),
    ];

    // Anonymous Gregorian algorithm for Easter Sunday
    private static DateOnly ComputeEaster(int year)
    {
        int a = year % 19, b = year / 100, c = year % 100;
        int d = b / 4, e = b % 4, f = (b + 8) / 25;
        int g = (b - f + 1) / 3;
        int h = (19 * a + b - d - g + 15) % 30;
        int i = c / 4, k = c % 4;
        int l = (32 + 2 * e + 2 * i - h - k) % 7;
        int m = (a + 11 * h + 22 * l) / 451;
        int month = (h + l - 7 * m + 114) / 31;
        int day   = ((h + l - 7 * m + 114) % 31) + 1;
        return new DateOnly(year, month, day);
    }

    public static Dictionary<DateOnly, string> GetHolidays(int year)
    {
        var result = new Dictionary<DateOnly, string>();

        foreach (var (month, day, name) in Fixed)
            result[new DateOnly(year, month, day)] = name;

        var easter = ComputeEaster(year);
        result[easter.AddDays(-2)] = "Good Friday";
        result[easter]             = "Easter Sunday";
        result[easter.AddDays(49)] = "Whit Sunday";

        return result;
    }

    public static Dictionary<DateOnly, string> GetShortenedDays(int year)
    {
        var result = new Dictionary<DateOnly, string>();
        foreach (var (month, day, name) in Shortened)
            result[new DateOnly(year, month, day)] = name;
        return result;
    }
}

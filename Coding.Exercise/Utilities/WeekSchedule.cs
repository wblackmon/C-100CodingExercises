namespace Coding.Exercise.Utilities;

public class WeekSchedule
{
    private readonly Dictionary<DayOfWeek, string?> _plans = new();

    public Dictionary<DayOfWeek, string?> Schedule => _plans;

    public WeekSchedule()
    {
        _plans = new Dictionary<DayOfWeek, string?>
        {
            { DayOfWeek.Monday, null },
            { DayOfWeek.Tuesday, null },
            { DayOfWeek.Wednesday, null },
            { DayOfWeek.Thursday, null },
            { DayOfWeek.Friday, null },
            { DayOfWeek.Saturday, null },
            { DayOfWeek.Sunday, null }
        };

    }

    //your code goes here
    public string? this[DayOfWeek input]
    {
        get
        {
            return _plans[input];
        }
        set
        {
            _plans[input] = value;
        }
    }

    public string? this[string input]
    {
        get
        {
            DayOfWeek day = ParseDay(input);
            return _plans[day];
        }
        set
        {
            DayOfWeek day = ParseDay(input);
            _plans[day] = value;
        }
    }

    private DayOfWeek ParseDay(string input)
    {
        if (Enum.TryParse<DayOfWeek>(input, true, out DayOfWeek dayOfWeek))
        {
            return dayOfWeek;
        }
        throw new ArgumentException("Invalid day of the week");

    }

}

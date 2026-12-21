namespace Coding.Exercise;

    public static class DayOfWeekExtensions
    {
        //your code goes here
        public static bool IsWeekend(this DayOfWeek day)
        {
            return day is DayOfWeek.Saturday or DayOfWeek.Sunday;
        }
    }

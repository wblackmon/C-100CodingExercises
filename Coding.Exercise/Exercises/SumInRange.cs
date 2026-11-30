namespace Coding.Exercise
{
    public partial class Exercise
    {
        public static int SumInRange(
            int start,
            int end,
            params int[] numbers)
        {
            if (start >= end)
            {
                return 0;
            }
            int sum = 0;
            end = end > numbers.Length ? numbers.Length : end;
            start = start < 0 ? 0 : start;
            //your code goes here
            for (int i = start; i < end; i++)
            {
                sum += numbers[i];
            }
            return sum;

        }

        public static int SumInRangeSlice(
            int start,
            int end,
            params int[] numbers)
        {
            if (start >= end)
            {
                return 0;
            }
            int sum = 0;
            end = end > numbers.Length ? numbers.Length : end;
            start = start < 0 ? 0 : start;
            //your code goes here
            int[] arr = numbers[start..end];
            foreach (var item in arr)
            {
                sum += item;
            }

            return sum;
        }

        public static int SumInRangeLINQ(
            int start,
            int end,
            params int[] numbers)
        {
            if (start >= end)
            {
                return 0;
            }
            int sum = 0;
            end = end > numbers.Length ? numbers.Length : end;
            start = start < 0 ? 0 : start;
            //your code goes here
            int[] arr = numbers[start..end];

            sum = arr.Sum();

            return sum;
        }
    }
}

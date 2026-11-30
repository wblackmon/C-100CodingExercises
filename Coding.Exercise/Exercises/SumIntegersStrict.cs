using EnumerablePrinter;

namespace Coding.Exercise;

public partial class Exercise
{
    public static int StrictSum(IEnumerable<int> numbers)
    {
        //your code goes here
        int sum = 0;
        try
        {
            foreach (int number in numbers)
            {

                sum = checked(sum + number);

            }
        }
        catch (OverflowException oe)
        {
            Console.WriteLine(oe.Message);
        }
        return sum;
    }

    public static int StrictSumLINQ(IEnumerable<int> numbers)
    {
        //your code goes here
        int sum = 0;
        try
        {

            sum = numbers.Sum();

        }
        catch (OverflowException oe)
        {
            Console.WriteLine(oe.Message);
            throw;
        }
        return sum;
    }
}
using System.Diagnostics;
using EnumerablePrinter.Extensions;

namespace Coding.Exercise
{
    public partial class Exercise
    {
        public static int CountHalvings(double value)
        {
            int count = 0;
            if (value < 0)
            {
                //throw new ArgumentException("Error: value is less than zero");
                Debug.WriteLine("Error: value is less than zero");
            }
            //your code goes here
            do
            {
                value /= 2.0;
                count += 1;

                string output = $"value: {value}, count: {count}";
                output.Print();

            } while (value >= 1.0);

            return count;
        }
    }
}
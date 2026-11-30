using System;
using System.Collections.Generic;

namespace Coding.Exercise
{
    public partial class Exercise
    {
        public static long SafeSum(IEnumerable<int> numbers)
        {
            //your code goes here
            long sum = 0;
            foreach (int number in numbers)
            {
                sum += number;
            }
            return sum;
        }
        public static long SafeSumLINQ(IEnumerable<int> numbers)
        {
            //your code goes here

            return numbers.Sum(number => (long)number);;
        }
    }
}
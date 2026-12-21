using System;
using System.Runtime.InteropServices;

namespace Coding.Exercise
{
    public class DiscountCodeGenerator
    {
        private readonly IRandom _random;
        private const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        public DiscountCodeGenerator(IRandom random)
        {
            _random = random;
        }

        public string GenerateDiscountCode(int length)
        {
            char[] code = new char[length];

            //your code goes here
            for (int i = 0; i < length; i++)
            {

                int index = _random.Next(0, Characters.Length);
                code[i] = Characters[index];
            }
            return new string(code);
        }
    }


    //those types allow tesing of the DiscountCodeGenerator
    public interface IRandom
    {
        int Next(int minValue, int maxValue);
    }

    public class RandomWrapper : IRandom
    {
        private readonly Random _random = new Random();

        public int Next(int minValue, int maxValue)
        {
            return _random.Next(minValue, maxValue);
        }
    }
}
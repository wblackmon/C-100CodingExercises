using System;

namespace Coding.Exercise
{
    public partial class Exercise
    {
        public static string ReadUntilEndMarker(string input)
        {
            //your code goes here
            int index = input.IndexOf("_END_", StringComparison.Ordinal);
            string result = index >= 0 ? input[..index] : input;
            return result;
        }
    }
}
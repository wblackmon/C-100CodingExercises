namespace Coding.Exercise;

public partial class Exercise
{
    public static (
        List<int> ints,
        List<string> strings,
        int unknownCount) SeparateObjects(List<object> objects)
    {
        List<int> numbers = new();
        List<string> snippets = new();
        int unknownCount = 0;
        //your code goes here
        foreach (object item in objects)
        {
            if (item is int number)
            {
                numbers.Add(number);
            }
            else if (item is string s)
            {
                snippets.Add(s);
            }
            else
            {
                unknownCount++;
            }
        }
        return (numbers, snippets, unknownCount);
    }

    public static (
        List<int> ints,
        List<string> strings,
        int unknownCount) SeparateObjectsLINQ(List<object> objects)
    {
        List<int> numbers = objects.OfType<int>().ToList();
        List<string> snippets = objects.OfType<string>().ToList();
        //your code goes here

        return (numbers, snippets, numbers.Count + snippets.Count);
    }
}


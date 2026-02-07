using App.Tools;

internal class Program
{
    static void Main()
    {
        Console.WriteLine(MathUtility.Add(2, 3));
        Console.WriteLine(MathUtility.Add(1.25, 2.5));
        Console.WriteLine(MathUtility.Add(1, 2, 4));
    }
}
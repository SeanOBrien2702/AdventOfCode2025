//AdventOfCode2025;
using AdventOfCode2025;

internal class Program
{

    static void Main(string[] args)
    {
        Console.Write("Select day: ");
        ConsoleKeyInfo key = Console.ReadKey();
        IChallenge day = new Day1();
        switch (key.KeyChar)
        {
            case '1':
                day = new Day1();
                day.ProcessChallenge();
                break;
            case '2':
                day = new Day2();
                day.ProcessChallenge();
                break;
            case '3':
                day = new Day3();
                day.ProcessChallenge();
                break;
            case '4':
                day = new Day4();
                day.ProcessChallenge();
                break;
            default:
                break;
        }
        Console.ReadLine();
    }
}
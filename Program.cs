// See https://aka.ms/new-console-template for more information
//AdventOfCode2025;

//Console.WriteLine("Hello, World!");
using AdventOfCode2025;

//AdventOfCode2025.Day1 day = new AdventOfCode2025.Day1();

internal class Program
{

    static void Main(string[] args)
    {
        Console.Write("Select day: ");
        ConsoleKeyInfo key = Console.ReadKey();
        //key.Key
        IChallenge day = new Day3();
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
            default:
                break;
        }
        
       // day.ProcessStarTwo();
        //Day6 day = new Day6();
        //day.Process();

        //Console.WriteLine("number lines "+ args.Count());


        Console.ReadLine();
    }
}
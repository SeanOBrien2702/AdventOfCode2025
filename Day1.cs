using System;
namespace AdventOfCode2025
{
    internal class Day1 : IChallenge
    {
        int dailSize =100;

        public void ProcessChallenge()
        {
            string fileText = ReadFile.Read("Day1Test.txt");
            int passowrd = 0;
            int part2Passowrd = 0;
            int position = 50;
            int previousPosition;
            string[] rotations = fileText.Split('\n');
            foreach (var rotation in rotations)
            {
                previousPosition = position;
                int turnAmount = MoveDial(rotation);
                part2Passowrd += Math.Abs(turnAmount / 100);
                position = FindPosition(previousPosition, turnAmount);
                
                if (position == 0 && previousPosition != 0)
                {
                    passowrd++;
                    Console.WriteLine("on 0 " + passowrd);
                }
            }
            Console.WriteLine("Total part 1 passwords found " + passowrd);
            Console.WriteLine("Total part 2 passwords found " + (passowrd + part2Passowrd));
        }

        int FindPosition(int pos, int turnAmount)
        {
            int position = pos + turnAmount % 100;
            if (position < 0)
            {
                position += dailSize;
            }
            else if (position >= dailSize)
            {
                position -= dailSize;
            }
            return position;
        }

        int MoveDial(string item)
        {
            int direction = item.Substring(0, 1) == "L" ? -1 : 1;
            int movement = int.Parse(item.Substring(1, item.Length - 1));
            return movement * direction;
        }        
    }
}
namespace AdventOfCode2025
{
    internal class Day2 : IChallenge
    {
        public void ProcessChallenge()
        {
            string fileText = ReadFile.Read("Day2.txt");
            long invalidIDs = 0;
            fileText = fileText.Replace("\r", string.Empty);
            fileText = fileText.Replace("\n", string.Empty);
            string[] info = fileText.Split(',');
            foreach (var item in info)
            {
                string[] data = item.Split('-');
                long start = long.Parse(data[0]);
                long end = long.Parse(data[1]);

                for (long i = start; i <= end; i++)
                {
                    string numString = i.ToString();
                    int numLenght = numString.Length;
                    if (numLenght % 2 == 0)
                    {
                        int firstHalf = int.Parse(numString.Substring(0, numLenght / 2));
                        int secondHalf = int.Parse(numString.Substring((numLenght / 2), numLenght / 2));
                        if (firstHalf == secondHalf)
                        {
                            Console.WriteLine(firstHalf + " " + secondHalf + "   error amount " + i);
                            invalidIDs += i;
                        }
                    }
                }
            }
            Console.WriteLine("Total invalidIDs " + invalidIDs);
        }
    }
}

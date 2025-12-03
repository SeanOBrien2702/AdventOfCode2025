namespace AdventOfCode2025
{
    internal class Day3 : IChallenge
    {
        public void ProcessChallenge()
        {
            string fileText = ReadFile.Read("Day3.txt");
            int totalVoltage = 0;
            fileText = fileText.Replace("\r", string.Empty);
            string[] banks = fileText.Split('\n');
            int buffer = 0;
            foreach (var bank in banks)
            {
                char[] batteries = bank.ToCharArray();
                int highestVoltage = 0;

                for (int i = 0; i < batteries.Length - 1; i++)
                {
                    for (int j = i + 1; j < batteries.Length; j++)
                    {
                        buffer = int.Parse(batteries[i].ToString() + batteries[j]);
                        if (buffer > highestVoltage)
                        {
                            highestVoltage = buffer;
                        }
                    }
                }
                Console.WriteLine("highest for bank " + highestVoltage);
                totalVoltage += highestVoltage;
            }
            Console.WriteLine("Total totalVoltage " + totalVoltage);
        }
    }
}

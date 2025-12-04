namespace AdventOfCode2025
{
    internal class Day4 : IChallenge
    {
        List<List<bool>> grid = new List<List<bool>>();
        List<Coordinates> coordinates = new List<Coordinates>();
        int[] offsets = new[] { -1, 0, 1 };
        public void ProcessChallenge()
        {
            string fileText = ReadFile.Read("Day4.txt");
            int accessableRolls = 0;
            int rollsRomoved = 0;
            string[] lines = fileText.Split('\r');
            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = lines[i].Replace("\n", String.Empty);
                Console.WriteLine(lines[i]);
                List<bool> row = new List<bool>();

                for (int j = 0; j < lines[i].Length; j++)
                {
                    row.Add(lines[i][j] == '@' ? true : false);
                }
                grid.Add(row);
            }

            int watchdog = 0;
            do
            {
                watchdog++;
                coordinates.Clear();
                FindNeigbours();
                rollsRomoved += RemovePaperRolls();
                if(watchdog > 100)
                {
                    Console.WriteLine("oh no! " + coordinates.Count);
                    break;
                }
            }
            while(coordinates.Count > 0);
            
            Console.WriteLine("Accessable rolls  " + accessableRolls);
            Console.WriteLine("Rolls removed " + rollsRomoved);
        }

        private int RemovePaperRolls()
        {
            foreach (var coord in coordinates)
            {
                grid[coord.XPos][coord.YPos] = false;
            }
            return coordinates.Count;
        }

        void FindNeigbours()
        {
            for (int i = 0; i < grid.Count; i++)
            {
                for (int j = 0; j < grid[i].Count; j++)
                {
                    if (grid[i][j])
                    {
                        int paperNeigbours = GetNeigbours(i, j);
                        if (paperNeigbours < 4)
                        {
                            coordinates.Add(new Coordinates(i, j));
                        }
                    }
                }
            }
        }

        private int GetNeigbours(int i, int j)
        {
            int paperNeigbours = 0;
            foreach (var rowOffset in offsets)
            {
                foreach (var colOffset in offsets)
                {
                    if ((rowOffset == 0 && colOffset == 0)) continue;

                    try
                    {
                        if (grid[i + rowOffset][j + colOffset])
                        {
                            paperNeigbours++;
                        }
                    }
                    catch (Exception e)
                    {
                        //Console.WriteLine("Out of index");
                    }
                }
            }
            return paperNeigbours;
        }
    }

    public class Coordinates
    {
        public int XPos;
        public int YPos;

        public Coordinates(int xPos, int yPos)
        {
            XPos = xPos;
            YPos = yPos;
        }
    }
}
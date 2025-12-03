using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2025
{
    public static class ReadFile
    {
        public static string Read(string fileName)
        {
            string contents = File.ReadAllText(fileName);
            //Console.WriteLine(contents);
            return contents;
        }
    }
}

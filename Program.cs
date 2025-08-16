using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratory_Activity_18
{
    class SeatingPlan
    {
        public string[,] Grid;
        public int Rows, Cols;

        public SeatingPlan(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            Grid = new string[rows, cols];
        }

        public bool AssignSeats(List<string> names, List<(string, string)> mustSitWith, List<(string, string)> mustSeparate)
        {
            int index = 0;

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    if (index < names.Count)
                        Grid[r, c] = names[index++];
                }
            }

            foreach (var pair in mustSitWith)
            {
                if (!AreInSameRow(pair.Item1, pair.Item2))
                    return false;
            }

            foreach (var pair in mustSeparate)
            {
                if (AreInSameRow(pair.Item1, pair.Item2))
                    return false;
            }

            return true;
        }

        private bool AreInSameRow(string name1, string name2)
        {
            for (int r = 0; r < Rows; r++)
            {
                bool found1 = false, found2 = false;
                for (int c = 0; c < Cols; c++)
                {
                    if (Grid[r, c] == name1) found1 = true;
                    if (Grid[r, c] == name2) found2 = true;
                }
                if (found1 && found2) return true;
            }
            return false;
        }

        public void PrintPlan()
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    Console.Write((Grid[r, c] ?? "----") + "\t");
                }
                Console.WriteLine();
            }
        }
    }
    class Program
    {
        static void Main()
        {
            List<string> names = new List<string> { "Ice", "Bobie", "Chary", "David", "Evana", "Frankie" };
            var mustSitWith = new List<(string, string)> { ("Ice", "Bobie") };
            var mustSeparate = new List<(string, string)> { ("Chary", "David") };

            SeatingPlan plan = new SeatingPlan(2, 3);

            if (plan.AssignSeats(names, mustSitWith, mustSeparate))
            {
                Console.WriteLine("Seating plan valid:");
                plan.PrintPlan();
            }
            else
            {
                Console.WriteLine("Impossible to seat everyone with given constraints.");
            }
        }
    }
}
            
        
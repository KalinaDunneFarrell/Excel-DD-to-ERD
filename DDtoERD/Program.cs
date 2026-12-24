using ClosedXML.Excel;
using System.Text;

namespace DDtoERD
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            // min 2 args, max 3
            // [0] = file path
            // [1] = single string of sheet names ("abc,xyz,lmnop" not "abc" "xyz" "lmnop")
            // [2] = optional bool, format only greens
            bool onlyGreen = false;

            if (args.Count() == 0)
            {
                Console.WriteLine("Path to Excel file not provided, cannot scan");
                return;
            }
            else if (args.Count() == 1)
            {
                Console.WriteLine("No target sheets provided, nothing to scan");
                return;
            }
            else if (args.Count() == 3)
            {
                if (bool.TryParse(args[2], out bool casted))
                    onlyGreen = casted;
                else
                    Console.WriteLine($"{args[2]} must be 'true' or 'false', defaulting to false");
            }

            XLWorkbook workbook = new(args[0]);
            string[] sheetNames = args[1].Split(',');
            StringBuilder output = new();

            foreach (string sheetName in sheetNames)
            {
                try
                {
                    SheetConfiguration config = SheetConfiguration.GetConfiguration(sheetName, onlyGreen);
                    IXLWorksheet sheet = workbook.Worksheet(sheetName);
                    new SheetParser(sheet, config, output).Parse();
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error parsing {sheetName}: {e.Message}");
                    continue;
                }
                Console.WriteLine($"Parsed {sheetName}");
            }
        }
    }
}
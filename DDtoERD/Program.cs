using ClosedXML.Excel;
using System.Text;
using TextCopy;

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

            // Parse the workbook
            foreach (string sheetName in sheetNames)
            {
                Console.WriteLine($"Parsing '{sheetName}'");
                try
                {
                    CellMetadataChecker checker = new(workbook);
                    SheetConfiguration config = SheetConfiguration.GetConfiguration(checker, sheetName, onlyGreen);
                    IXLWorksheet sheet = workbook.Worksheet(sheetName);
                    ParseSheet(sheet, config, output);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error parsing worksheet '{sheetName}': {e.Message}\n");
                    continue;
                }
                Console.WriteLine($"Parsed '{sheetName}'\n");
            }

            // Paste output into user's clipboard
            ClipboardService.SetText(output.ToString());
            Console.WriteLine("Output copied to clipboard");
        }

        /// <summary>
        /// Parse an entire sheet and use the string builder to create the output
        /// </summary>
        private static void ParseSheet(IXLWorksheet sheet, SheetConfiguration config, StringBuilder output)
        {
            Table? currentTable = null;

            // for each row, skipping 1st row
            for (int i = 2; i <= sheet.RowsUsed().Count(); i++)
            {
                IXLRow row = sheet.Row(i);

                if (config.ShouldStopParsing(row))
                    break;

                // Get group name
                RowParser parser = new(row, config);
                string groupingName = parser.ParseGroupingName();

                // starting new table
                if (currentTable == null || !string.Equals(groupingName, currentTable.GroupingName))
                {
                    // format the table & add output if it exists & has attributes
                    if (currentTable != null && currentTable.Attributes.Count() > 0)
                        output.AppendLine(currentTable.Format());

                    // start new table & print any warnings
                    currentTable = new Table(groupingName, parser.ParseSchemaName(), parser.ParseLogicalName());
                    if (currentTable.Warnings.Count() > 0)
                    {
                        foreach (string warning in currentTable.Warnings)
                            Console.WriteLine($" > Warning for row {i}: {warning}");
                    }
                }
                else
                {
                    // Do not skip table definitions
                    if (config.ShouldSkipRow(row))
                        continue;

                    // adding attribute to current table
                    Attribute attribute = parser.ParseAttribute();
                    currentTable.Attributes.Add(attribute);
                    if (attribute.Warnings.Count() > 0)
                    {
                        foreach (string warning in attribute.Warnings)
                            Console.WriteLine($" > Warning for row {i}: {warning}");
                    }
                }
            }

            // format the last table & add output if it exists & has attributes
            if (currentTable != null && currentTable.Attributes.Count() > 0)
                output.AppendLine(currentTable.Format());
        }
    }
}
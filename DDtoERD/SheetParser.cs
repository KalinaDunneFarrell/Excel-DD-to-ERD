using ClosedXML.Excel;
using System.Text;

namespace DDtoERD
{
    internal class SheetParser
    {
        private readonly IXLWorksheet _sheet;
        private readonly SheetConfiguration _config;
        private readonly StringBuilder _output;

        internal SheetParser(IXLWorksheet sheet, SheetConfiguration config, StringBuilder output)
        {
            _sheet = sheet;
            _config = config;
            _output = output;
        }

        /// <summary>
        /// Main method of the class: read the sheet and build the output
        /// </summary>
        internal void Parse()
        {
            // TODO: SheetParser.Parse() method
            Table currentTable;

            // for each row, skipping 1st row
            // 1. Get group name
            // // If different, start new table
            // // // If current table Attributes.Count >1, add Table.Format to output
            // // //  then overwrite currenttable wth the row just read
            // // If same, add attribute to current table

        }
    }
}

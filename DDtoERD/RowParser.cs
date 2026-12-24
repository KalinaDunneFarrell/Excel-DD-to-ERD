using ClosedXML.Excel;

namespace DDtoERD
{
    internal class RowParser
    {
        private IXLRow _row;
        private SheetConfiguration _config;

        internal RowParser(IXLRow row, SheetConfiguration config)
        {
            _row = row;
            _config = config;
        }

        /// <summary>
        /// Turn the entire row into an attribute
        /// </summary>
        internal Attribute ParseAttribute()
        {
            return new Attribute(
                schemaName: ParseSchemaName(),
                logicalName: ParseLogicalName(),
                datatype: ParseDatatype(),
                relation: ParseRelation()
            );
        }

        /// <summary>
        /// Read the Table-Grouping cell and return as formatted string
        /// </summary>
        internal string ParseGroupingName()
        {
            // TODO: Read grouping name based on config, format to remove leading/trail notes, & return
            return "";
        }

        /// <summary>
        /// Read the Schema name cell and return as formatted string
        /// </summary>
        internal string ParseSchemaName()
        {
            // TODO: Read schema name based on config, format to remove leading/trail notes, & return
            return "";
        }

        /// <summary>
        /// Read the Logical name cell and return as formatted string
        /// </summary>
        internal string ParseLogicalName()
        {
            // TODO: Read logical name based on config, format to remove leading/trail notes, & return
            return "";
        }

        /// <summary>
        /// Read the datatype cell and return as formatted string
        /// </summary>
        internal string ParseDatatype()
        {
            // TODO: Read datatype based on config, format to remove leading/trail notes, & return
            return "";
        }

        /// <summary>
        /// Read the relation cell and return as formatted string
        /// </summary>
        internal string ParseRelation()
        {
            // TODO: Read relation based on config, format to remove leading/trail notes, & return
            return "";
        }
    }
}

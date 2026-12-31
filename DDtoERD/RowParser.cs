using ClosedXML.Excel;

namespace DDtoERD
{
    internal class RowParser
    {
        private readonly IXLRow _row;
        private readonly SheetConfiguration _config;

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
                datatype: FormatDataType(_row.Cell(_config.Columns.DataType).GetString().Trim()),
                relation: _row.Cell(_config.Columns.Relation).GetString().Trim()
            );
        }

        /// <summary>
        /// Read the Table-Grouping cell and return as formatted string
        /// </summary>
        internal string ParseGroupingName()
        {
            string name = _row.Cell(_config.Columns.TableGroupName).GetString().Trim();

            // Remove leading asterisk
            name = name.TrimStart('*').Trim();

            // Remove leading (...)
            if (name.StartsWith('('))
            {
                int closingBracket = name.IndexOf(')');
                if (closingBracket >= 0)
                    name = name[(closingBracket + 1)..].Trim();
            }

            // Remove trailing (...)
            int openingBracket = name.IndexOf('(');
            if (openingBracket >= 0)
                name = name[..openingBracket].Trim();

            return name;
        }

        /// <summary>
        /// Read the Schema name cell and return as formatted string
        /// </summary>
        internal string ParseSchemaName()
        {
            return _row.Cell(_config.Columns.SchemaName).GetString().Trim();
        }

        /// <summary>
        /// Read the Logical name cell and return as formatted string
        /// </summary>
        internal string ParseLogicalName()
        {
            return _row.Cell(_config.Columns.LogicalName).GetString().Trim();
        }


        /// <summary>
        /// Turn the many ways a datatype is written into a single format
        /// </summary>
        private static string FormatDataType(string longType)
        {
            longType = longType.ToLowerInvariant();
            int bracketPos = longType.IndexOf('(');
            string label = bracketPos >= 0
                ? longType[..bracketPos].Trim()
                : longType;
            string suffix = bracketPos >= 0
                ? longType[bracketPos..]
                : string.Empty;
            return label switch
            {
                "unique identifier" => "guid [pk]",
                "single line of text" => "text" + suffix,
                "multiple lines of text" => "multitext" + suffix,
                "whole number" => "number" + suffix,
                "date only" => "dateonly",
                "date and time" => "datetime",
                "global choice" => "choice",
                "local choice" => "choice",
                "choice" => "choice",
                "lookup" => "lookup",
                "yes/no" => "yesno",
                "primary name" => "text",
                _ => suffix switch
                {
                    "(concat)" => "concat",
                    "(concat,201)" => "concat",
                    _ => label + suffix
                }
            };
            // maybe get relationship if choice to verify y/n (becomes choice(yn)
        }
    }
}

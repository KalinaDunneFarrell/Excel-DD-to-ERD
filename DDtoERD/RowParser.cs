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
            string name = _row.Cell(_config.Columns.TableGroupName).Value.ToString()?.Trim() ?? "";
            // Remove leading *(...)
            if (name.StartsWith("*("))
            {
                int endBracket = name.IndexOf(')');
                if (endBracket >= 0)
                    name = name[(endBracket + 1)..];
            }
            // Remove trailing (...)
            int bracketPos = name.IndexOf('(');
            if (bracketPos >= 0)
                name = name[..bracketPos];
            return name;
        }

        /// <summary>
        /// Read the Schema name cell and return as formatted string
        /// </summary>
        internal string ParseSchemaName()
        {
            return _row.Cell(_config.Columns.SchemaName).Value.ToString()?.Trim() ?? "";
        }

        /// <summary>
        /// Read the Logical name cell and return as formatted string
        /// </summary>
        internal string ParseLogicalName()
        {
            return _row.Cell(_config.Columns.LogicalName).Value.ToString()?.Trim() ?? "";
        }

        /// <summary>
        /// Read the datatype cell and return as formatted string
        /// </summary>
        internal string ParseDatatype()
        {
            string type = _row.Cell(_config.Columns.DataType).Value.ToString()?.Trim() ?? "";
            return FormatDataType(type);
        }

        /// <summary>
        /// Read the relation cell and return as formatted string
        /// </summary>
        internal string ParseRelation()
        {
            return _row.Cell(_config.Columns.Relation).Value.ToString()?.Trim() ?? "";
        }


        /// <summary>
        /// Turn the many ways a datatype is written into a single format
        /// </summary>
        private string FormatDataType(string longType)
        {
            longType = longType.ToLower();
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
                "multiple lines of text" => "multi_text" + suffix,
                "whole number" => "number" + suffix,
                "date only" => "dateonly",
                "date and time" => "datetime",
                "global choice" => "choice",
                "local choice" => "choice",
                "choice" => "choice",
                "lookup" => "lookup",
                "yes/no" => "yes_no",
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

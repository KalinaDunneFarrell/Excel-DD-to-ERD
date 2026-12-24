// Diagram objects = tables & columns
// Columns here means the field on a table

namespace DDtoERD
{
    internal class Table
    {
        internal string GroupingName { get; private set; }
        internal string SchemaName { get; private set; }
        internal string LogicalName { get; private set; }
        internal List<Attribute> Attributes = new();
        internal List<string> Warnings = new();

        internal Table(string groupingName, string schemaName, string logicalName)
        {
            GroupingName = groupingName.Trim();
            SchemaName = schemaName.Trim();
            LogicalName = logicalName.Trim();

            // Check schema & logical names
            Warnings = new Attribute(SchemaName, LogicalName, "Table").Warnings;
        }

        /// <summary>
        /// Turn this Table into the DBDiagram.io syntax
        /// </summary>
        internal string Format()
        {
            string TAB = "   ";
            string definition = $"Table {LogicalName} {{\n";
            string attributes = "";
            foreach (Attribute attribute in Attributes)
            {
                if (attribute.IsIdAttribute)
                    attributes += $"{TAB}id guid [pk]";
                else
                    attributes += $"{TAB}{attribute.Format()}";
                attributes += "\n";
            }
            return definition + attributes + "}\n";
        }

    }


    /// <summary>
    /// Represents an attribute on a table
    /// </summary>
    internal class Attribute
    {
        internal string? SchemaName { get; private set; }
        internal string? LogicalName { get; private set; }
        internal string? DataType { get; private set; }
        internal string? Relation { get; private set; }

        internal bool IsIdAttribute { get; set; } = false;

        /// <summary>
        /// Collection of warnings to print to console
        /// </summary>
        internal List<string> Warnings { get; } = new();

        /// <summary>
        /// Create an attribute without a relation
        /// </summary>
        internal Attribute(string schemaName, string logicalName, string datatype)
        {
            // ID is overridden
            if (string.Equals(schemaName, "ID") && string.Equals(logicalName, "ID"))
                IsIdAttribute = true;

            // Not id - construct normally
            else
            {
                SchemaName = schemaName.Trim();
                LogicalName = logicalName.Trim();
                DataType = datatype.Trim();

                CheckLogicalIsLowercase();
                CheckSchemaLogicalMatch();
            }
        }

        /// <summary>
        /// Create an attribute with a relation
        /// </summary>
        internal Attribute(string schemaName, string logicalName, string datatype, string relation)
            : this(schemaName, logicalName, datatype)
        {
            if (string.Equals(datatype.ToLower(), "lookup"))
                Relation = relation.Trim();
            else
                Warnings.Add($"Skipping relation since it is '{datatype}', not 'lookup'");
        }

        /// <summary>
        /// Turn this attribute into the DBDiagram.io syntax
        /// </summary>
        internal string Format()
        {
            string output = LogicalName + " " + DataType;
            if (Relation != null)
                output += " " + $"[ref: > {Relation}.id]";
            return output;
        }

        /// <summary>
        /// Check if the logical name is written in lowercase
        /// </summary>
        private void CheckLogicalIsLowercase()
        {
            if (!string.Equals(LogicalName, LogicalName!.ToLower()))
                Warnings.Add($"Logical name '{LogicalName}' is not lower case");
        }

        /// <summary>
        /// Check if the logical name is just the lowercase version of the schema name
        /// </summary>
        private void CheckSchemaLogicalMatch()
        {
            // Set both to lower to make sure it's not triggering because logical isn't lower
            if (!string.Equals(SchemaName!.ToLower(), LogicalName!.ToLower()))
                Warnings.Add($"Schema and logical names do not match: {SchemaName}, {LogicalName}");
        }
    }
}

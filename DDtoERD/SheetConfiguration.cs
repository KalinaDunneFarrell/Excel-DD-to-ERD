using ClosedXML.Excel;

namespace DDtoERD
{
    internal class SheetConfiguration
    {
        internal ColumnConfiguration Columns;
        private readonly List<Func<IXLCell, bool>> _skipConditions;
        private readonly Func<IXLRow, bool>? _stopCondition = null;

        /// <summary>
        /// Define a sheet with a stop condition
        /// </summary>
        private SheetConfiguration(ColumnConfiguration columns, Func<IXLCell,
            bool>[] skipConditions, Func<IXLRow, bool>? stopCondition = null)
        {
            Columns = columns;
            _skipConditions = skipConditions.ToList()!;
            _stopCondition = stopCondition;
        }

        /// <summary>
        /// Get the configuration for the current sheet
        /// </summary>
        /// <remarks>MUST BE UPDATED FOR THE OFFICAL DD</remarks>
        internal static SheetConfiguration GetConfiguration(string sheetName, bool onlyGreen)
        {
            Func<IXLCell, bool>[] commonConditions =
            {
                SkipConditionLibrary.IsRedFont,
                SkipConditionLibrary.IsYellowFill,
                SkipConditionLibrary.IsStrikethrough
            };


            // based on name (lower) create the 
            return sheetName.Trim().ToLowerInvariant() switch
            {
                "core" => Create(
                    onlyGreen,
                    new ColumnConfiguration(Column.D, Column.F),
                    skipConditions: commonConditions
                ),

                "sales" => Create(
                    onlyGreen,
                    new ColumnConfiguration(Column.D, Column.E),
                    skipConditions: commonConditions.Append(SkipConditionLibrary.IsOrangeFill).ToArray()
                ),

                "operations" => Create(
                    onlyGreen,
                    new ColumnConfiguration(Column.E, Column.F),
                    skipConditions: commonConditions
                ),

                "support" => Create(
                    onlyGreen,
                    new ColumnConfiguration(Column.D, Column.E),
                    skipConditions: commonConditions,
                    stopCondition: StopConditionLibrary.IsGreyLine
                ),

                _ => throw new Exception($"Sheet '{sheetName.Trim()}' not supported")
            };
        }

        /// <summary>
        /// Create a sheet configuration
        /// </summary>
        /// <param name="checker">CellMetadataChecker used for skip and stop conditions</param>
        /// <param name="columns">Collection of column indexes used to parse the sheet</param>
        /// <param name="onlyGreen">Only display green fields?</param>
        /// <param name="skipConditions">Functions where if they return true, skip the row</param>
        /// <param name="stopCondition">A function that will the sheet parsing at that row</param>
        private static SheetConfiguration Create(
            bool onlyGreen,
            ColumnConfiguration columns,
            Func<IXLCell, bool>[] skipConditions,
            Func<IXLRow, bool>? stopCondition = null
        )
        {
            List<Func<IXLCell, bool>> conditions = skipConditions.ToList();

            if (onlyGreen)
                conditions.Insert(0, SkipConditionLibrary.IsNotGreen);

            conditions.AddRange(skipConditions);

            return new SheetConfiguration(columns, skipConditions, stopCondition);
        }

        /// <summary>
        /// Determine if the row should be skipped based on the first cell in the row
        /// </summary>
        internal bool ShouldSkipRow(IXLRow row)
        {
            IXLCell cell = row.Cell(1);
            return _skipConditions.Any(condition => condition(cell));
        }

        /// <summary>
        /// Run the Stop Condition, if configured
        /// </summary>
        internal bool ShouldStopParsing(IXLRow row)
        {
            if (_stopCondition == null)
                return false;
            else
                return _stopCondition(row);
        }
    }


    /// <summary>
    /// Defines which sheet columns contain which data
    /// </summary>
    internal class ColumnConfiguration
    {
        /// <summary>
        /// Constructor with 2 mandatory fields
        /// </summary>
        /// <remarks>table group name, schema name, and logical name have defaults and are optional</remarks>
        internal ColumnConfiguration(
            Column datatype, Column relation,
            Column tableGroupName = Column.A, Column schemaName = Column.B, Column logicalName = Column.C)
        {
            TableGroupName = (int)tableGroupName;
            SchemaName = (int)schemaName;
            LogicalName = (int)logicalName;
            DataType = (int)datatype;
            Relation = (int)relation;
        }

        /// <summary>Column used to group table fields together</summary>
        /// <remarks>Defaults to column A</remarks>
        internal int TableGroupName { get; }

        /// <summary>Column containing the table or field's schema name</summary>
        /// <remarks>Defaults to column B</remarks>
        internal int SchemaName { get; }

        /// <summary>Column containing the table or field's logical name</summary>
        /// <remarks>Defaults to column B</remarks>
        internal int LogicalName { get; }

        /// <summary>Column containing the D365 data type</summary>
        /// <remarks>Mandatory in constructor, no default</remarks>
        internal int DataType { get; }

        /// <summary>Column containing relation to another table (for lookups)</summary>
        /// <remarks>Mandatory in constructor, no default</remarks>
        internal int Relation { get; }

    }

    /// <summary>
    /// Excel column letter to int index 'map'. Used to prevent magic numbers
    /// </summary>
    internal enum Column
    {
        A = 1, B = 2, C = 3, D = 4,
        E = 5, F = 6, G = 7, H = 8
    }
}

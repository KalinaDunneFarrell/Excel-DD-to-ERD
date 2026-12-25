using ClosedXML.Excel;

namespace DDtoERD
{
    internal class SheetConfiguration
    {
        internal ColumnConfiguration Columns;
        private readonly List<Func<IXLCell, bool>> _skipConditions;
        private readonly Func<IXLRow, bool>? _stopCondition = null;

        /// <summary>
        /// Define a sheet without any stop conditions
        /// </summary>
        private SheetConfiguration(ColumnConfiguration columns, params Func<IXLCell, bool>[] skipConditions)
        {
            Columns = columns;
            _skipConditions = skipConditions.ToList()!;
        }

        /// <summary>
        /// Define a sheet with a stop condition
        /// </summary>
        private SheetConfiguration(ColumnConfiguration columns, Func<IXLRow, bool> stopCondition, params Func<IXLCell, bool>[] skipConditions)
            : this(columns, skipConditions)
        {
            _stopCondition = stopCondition;
        }

        /// <summary>
        /// Get the configuration for the current sheet
        /// </summary>
        /// <remarks>MUST BE UPDATED FOR THE OFFICAL DD</remarks>
        internal static SheetConfiguration GetConfiguration(CellMetadataChecker checker, string sheetName, bool onlyGreen)
        {
            // based on name (lower) create the 
            return sheetName.Trim().ToLowerInvariant() switch
            {
                "core" => Create(
                    checker, onlyGreen,
                    new ColumnConfiguration(Column.D, Column.F),
                    skipConditions: new Func<IXLCell, bool>[]
                    {
                        cell => SkipConditionLibrary.IsRedFont(checker, cell),
                        cell => SkipConditionLibrary.IsYellowFill(checker, cell),
                        SkipConditionLibrary.IsStrikethrough
                    }
                ),

                "sales" => Create(
                    checker, onlyGreen,
                    new ColumnConfiguration(Column.D, Column.E),
                    skipConditions: new Func<IXLCell, bool>[]
                    {
                        cell => SkipConditionLibrary.IsRedFont(checker, cell),
                        cell => SkipConditionLibrary.IsYellowFill(checker, cell),
                        SkipConditionLibrary.IsStrikethrough,
                        cell => SkipConditionLibrary.IsOrangeFill(checker, cell)
                    }
                ),

                "operations" => Create(
                    checker, onlyGreen,
                    new ColumnConfiguration(Column.E, Column.F),
                    skipConditions: new Func<IXLCell, bool>[]
                    {
                        cell => SkipConditionLibrary.IsRedFont(checker, cell),
                        cell => SkipConditionLibrary.IsYellowFill(checker, cell),
                        SkipConditionLibrary.IsStrikethrough
                    }
                ),

                "support" => Create(
                    checker, onlyGreen,
                    new ColumnConfiguration(Column.D, Column.E),
                    skipConditions: new Func<IXLCell, bool>[]
                    {
                        cell => SkipConditionLibrary.IsRedFont(checker, cell),
                        cell => SkipConditionLibrary.IsYellowFill(checker, cell),
                        SkipConditionLibrary.IsStrikethrough
                    },
                    stopCondition: row => StopConditionLibrary.IsGreyLine(checker, row)
                ),

                _ => throw new Exception($"{sheetName.Trim().ToLowerInvariant()} not supported")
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
            CellMetadataChecker checker,
            bool onlyGreen,
            ColumnConfiguration columns,
            Func<IXLCell, bool>[] skipConditions,
            Func<IXLRow, bool>? stopCondition = null
        )
        {
            var conditions = new List<Func<IXLCell, bool>>();

            if (onlyGreen)
                conditions.Add(cell => SkipConditionLibrary.IsNotGreen(checker, cell));

            conditions.AddRange(skipConditions);

            return stopCondition is null
                ? new SheetConfiguration(columns, conditions.ToArray())
                : new SheetConfiguration(columns, stopCondition, conditions.ToArray());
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
            _tableGroupName = tableGroupName;
            _schemaName = schemaName;
            _logicalName = logicalName;
            _dataType = datatype;
            _relation = relation;
        }

        // Storing as Columns
        private Column _tableGroupName { get; }
        private Column _schemaName { get; }
        private Column _logicalName { get; }
        private Column _dataType { get; }
        private Column _relation { get; }


        // Expose as ints
        /// <summary>Column used to group table fields together</summary>
        /// <remarks>Defaults to column A</remarks>
        internal int TableGroupName => (int)_tableGroupName;

        /// <summary>Column containing the table or field's schema name</summary>
        /// <remarks>Defaults to column B</remarks>
        internal int SchemaName => (int)_schemaName;

        /// <summary>Column containing the table or field's logical name</summary>
        /// <remarks>Defaults to column B</remarks>
        internal int LogicalName => (int)_logicalName;

        /// <summary>Column containing the D365 data type</summary>
        /// <remarks>Mandatory in constructor, no default</remarks>
        internal int DataType => (int)_dataType;

        /// <summary>Column containing relation to another table (for lookups)</summary>
        /// <remarks>Mandatory in constructor, no default</remarks>
        internal int Relation => (int)_relation;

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

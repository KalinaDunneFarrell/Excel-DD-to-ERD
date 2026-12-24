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
        internal static SheetConfiguration GetConfiguration(string sheetname, bool onlyGreen)
        {
            sheetname = sheetname.Trim().ToLower();
            SheetConfiguration config = (sheetname) switch
            {
                "core" => SC_Core,
                "sales" => SC_Sales,
                "operations" => SC_Operations,
                "support" => SC_Support,
                _ => throw new Exception($"{sheetname} not supported")
            };

            if (onlyGreen)
                config._skipConditions.Add(SkipConditionLibrary.IsNotGreen);

            return config;
        }

        // Define configuration for each sheet in the workbook
        /// <summary>Configuration for the 'Core' sheet</summary>
        private static readonly SheetConfiguration SC_Core = new SheetConfiguration
        (
            new ColumnConfiguration(datatype: Column.D, relation: Column.F),
            SkipConditionLibrary.IsRedFont, SkipConditionLibrary.IsYellowFill, SkipConditionLibrary.IsStrikethrough
        );

        /// <summary>Configuration for the 'Sales' sheet</summary>
        private static readonly SheetConfiguration SC_Sales = new SheetConfiguration
        (
            new ColumnConfiguration(datatype: Column.D, relation: Column.E),
            SkipConditionLibrary.IsRedFont, SkipConditionLibrary.IsYellowFill, SkipConditionLibrary.IsStrikethrough,
            SkipConditionLibrary.IsOrangeFill
        );

        /// <summary>Configuration for the 'Operarions' sheet</summary>
        private static readonly SheetConfiguration SC_Operations = new SheetConfiguration
        (
            new ColumnConfiguration(datatype: Column.E, relation: Column.F),
            SkipConditionLibrary.IsRedFont, SkipConditionLibrary.IsYellowFill, SkipConditionLibrary.IsStrikethrough
        // Specifically contains orange fill that is not meant to be skipped
        );

        /// <summary>Configuration for the 'Support' sheet</summary>
        private static readonly SheetConfiguration SC_Support = new SheetConfiguration
        (
            new ColumnConfiguration(datatype: Column.D, relation: Column.F),
            StopConditionLibrary.IsGreyLine,
            SkipConditionLibrary.IsRedFont, SkipConditionLibrary.IsYellowFill, SkipConditionLibrary.IsStrikethrough
        );


        internal bool ShouldSkipRow(IXLRow row)
        {
            // TODO: implement SkipConditions.Any()
            return false;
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

    /// <summary>
    /// Collection of functions meant to be used to check a cell to see if the row should be skipped
    /// </summary>
    internal static class SkipConditionLibrary
    {
        // TODO: Do I need an 'if empty'?

        internal static bool IsNotGreen(IXLCell cell)
        {
            // TODO: check if the cell is filled with green or is green text
            // Skipping when not green, so if it is green: return false, if it isn't green: return true
            return false;
        }

        internal static bool IsRedFont(IXLCell cell)
        {
            // TODO: Check if cell is red font
            return false;
        }

        internal static bool IsYellowFill(IXLCell cell)
        {
            // TODO: Check if cell is yellow fill
            return false;
        }

        internal static bool IsOrangeFill(IXLCell cell)
        {
            // TODO: Check if cell is orange fill
            return false;
        }

        internal static bool IsStrikethrough(IXLCell cell)
        {
            // TODO: Check if cell is strikethrough
            return false;
        }
    }

    /// <summary>
    /// Collection of methods used to check if the sheet should stop processing
    /// </summary>
    /// <remarks>Really only for TP, but is a separate class to match the format of SkipConditions</remarks>
    internal static class StopConditionLibrary
    {
        internal static bool IsGreyLine(IXLRow row)
        {
            // TODO: Check if row is fully empty & filled grey
            return false;
        }
    }
}

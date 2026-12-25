using ClosedXML.Excel;
// can't import System.Drawing.Color because it overlaps with the ClosedXML.Excel.Color

namespace DDtoERD
{
    /// <summary>
    /// Collection of functions meant to be used to check a cell to see if the row should be skipped
    /// </summary>
    /// <remarks>Return true = skip, return false = parse</remarks>
    internal static class SkipConditionLibrary
    {
        internal static bool IsEmpty(IXLCell cell)
        {
            return cell.IsEmpty();
        }

        internal static bool IsNotGreen(CellMetadataChecker checker, IXLCell cell)
        {
            bool isGreenFont = checker.FontIsStandardColor(cell, StandardColors.Green) || checker.FontIsStandardColor(cell, StandardColors.LightGreen);
            bool isGreenFill = checker.FillIsStandardColor(cell, StandardColors.Green) || checker.FillIsStandardColor(cell, StandardColors.LightGreen);

            // if green font or fill, return false
            return !(isGreenFont || isGreenFill);
        }

        internal static bool IsRedFont(CellMetadataChecker checker, IXLCell cell)
        {
            return checker.FontIsStandardColor(cell, StandardColors.Red);
        }

        internal static bool IsYellowFill(CellMetadataChecker checker, IXLCell cell)
        {
            return checker.FillIsStandardColor(cell, StandardColors.Yellow);
        }

        internal static bool IsOrangeFill(CellMetadataChecker checker, IXLCell cell)
        {
            return checker.FillIsStandardColor(cell, StandardColors.Orange);
        }

        internal static bool IsStrikethrough(IXLCell cell)
        {
            return cell.Style.Font.Strikethrough;
        }
    }

    /// <summary>
    /// Collection of methods used to check if the sheet should stop processing
    /// </summary>
    /// <remarks>Really only for TP, but is a separate class to match the format of SkipConditions</remarks>
    internal static class StopConditionLibrary
    {
        internal static bool IsGreyLine(CellMetadataChecker checker, IXLRow row)
        {
            // do not skip if it has data
            if (!row.IsEmpty())
                return false;

            // if any cell (chekc first 10) isn't grey, this is not a dividing line
            for (int i = 1; i <= 10; i++)
            {
                IXLCell cell = row.Cell(i);
                if (!checker.FillisThemeColor(cell, ThemeColors.Grey25.Theme, ThemeColors.Grey25.Tint))
                    return false;
            }

            // empty row all filled with grey = dividing line
            return true;
        }
    }


    /// <summary>
    /// General methods to check a cell against a color
    /// </summary>
    internal class CellMetadataChecker
    {
        private readonly IXLWorkbook _workbook;
        internal CellMetadataChecker(IXLWorkbook workbook)
        {
            _workbook = workbook;
        }

        internal bool FillIsStandardColor(IXLCell cell, System.Drawing.Color target)
        {
            XLColor fillColor = cell.Style.Fill.BackgroundColor;
            if (fillColor.ColorType == XLColorType.Color)
            {
                System.Drawing.Color current = fillColor.Color;
                if (current == target)
                    return true;
            }
            return false;
        }

        internal bool FontIsStandardColor(IXLCell cell, System.Drawing.Color target)
        {
            XLColor fontColor = cell.Style.Font.FontColor;
            if (fontColor.ColorType == XLColorType.Color)
            {
                System.Drawing.Color current = fontColor.Color;
                if (current == target)
                    return true;
            }
            return false;
        }

        internal bool FillisThemeColor(IXLCell cell, XLThemeColor targetTheme, double targetTint)
        {
            XLColor fill = cell.Style.Fill.BackgroundColor;

            return fill.ColorType == XLColorType.Theme
                && fill.ThemeColor == targetTheme
                && Math.Abs(fill.ThemeTint - targetTint) < 0.001; // doubles can be weird
        }
    }

    /// <summary>
    /// Standard excel colors that do not change based on theme
    /// </summary>
    internal static class StandardColors
    {
        internal static System.Drawing.Color Red = System.Drawing.Color.FromArgb(red: 255, green: 0, blue: 0); // ff0000
        internal static System.Drawing.Color Yellow = System.Drawing.Color.FromArgb(red: 255, green: 255, blue: 0); // ffff00
        internal static System.Drawing.Color Orange = System.Drawing.Color.FromArgb(red: 255, green: 192, blue: 0); // ffc000
        internal static System.Drawing.Color Green = System.Drawing.Color.FromArgb(red: 0, green: 176, blue: 80); // 00b050
        internal static System.Drawing.Color LightGreen = System.Drawing.Color.FromArgb(red: 146, green: 208, blue: 80); // 92d050

    }

    /// <summary>
    /// Theme-specific excel colours: arrays where [0] is the theme color and [1] is the tint
    /// </summary>
    internal static class ThemeColors
    {
        internal static readonly (XLThemeColor Theme, double Tint) Grey25 = (XLThemeColor.Background1, -0.25); // bfbfbf White, Background 1, Darker 25%
    }
}

using ClosedXML.Excel;
using System.Drawing;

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

        internal static bool IsNotGreen(IXLCell cell)
        {
            bool isGreenFont = CellMetadataChecker.FontIsColor(cell, StandardColors.Green) || CellMetadataChecker.FontIsColor(cell, StandardColors.LightGreen);
            bool isGreenFill = CellMetadataChecker.FillIsColor(cell, StandardColors.Green) || CellMetadataChecker.FillIsColor(cell, StandardColors.LightGreen);

            // if green font or fill, return false
            return !(isGreenFont || isGreenFill);
        }

        internal static bool IsRedFont(IXLCell cell)
        {
            return CellMetadataChecker.FontIsColor(cell, StandardColors.Red);
        }

        internal static bool IsYellowFill(IXLCell cell)
        {
            return CellMetadataChecker.FillIsColor(cell, StandardColors.Yellow);
        }

        internal static bool IsOrangeFill(IXLCell cell)
        {
            return CellMetadataChecker.FillIsColor(cell, StandardColors.Orange);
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
        internal static bool IsGreyLine(IXLRow row)
        {
            // do not skip if it has data
            if (!row.IsEmpty())
                return false;

            // if any cell isn't grey, this is not a dividing line
            foreach (IXLCell cell in row.Cells())
            {
                if (!CellMetadataChecker.FillIsColor(cell, StandardColors.Grey25))
                    return false;
            }

            // empty row all filled with grey = dividing line
            return true;
        }
    }


    /// <summary>
    /// General methods to check a cell against a color
    /// </summary>
    internal static class CellMetadataChecker
    {
        internal static bool FillIsColor(IXLCell cell, Color color)
        {
            XLColor fillColor = cell.Style.Fill.BackgroundColor;
            if (fillColor.ColorType == XLColorType.Color)
            {
                Color c = fillColor.Color;
                if (c.R > color.R && c.G > color.G && c.B < color.B)
                    return true;
            }
            return false;
        }

        internal static bool FontIsColor(IXLCell cell, Color color)
        {
            XLColor fontColor = cell.Style.Font.FontColor;
            if (fontColor.ColorType == XLColorType.Color)
            {
                Color c = fontColor.Color;
                if (c.R > color.R && c.G < color.G && c.B < color.B)
                    return true;
            }
            return false;
        }
    }

    /// <summary>
    /// Standard excel colors
    /// </summary>
    internal static class StandardColors
    {
        internal static Color Red = Color.FromArgb(red: 200, green: 100, blue: 100);
        internal static Color Yellow = Color.FromArgb(red: 200, green: 200, blue: 150);
        internal static Color Orange = Color.FromArgb(red: 255, green: 192, blue: 0);
        internal static Color Green = Color.FromArgb(red: 146, green: 208, blue: 80);
        internal static Color LightGreen = Color.FromArgb(red: 198, green: 239, blue: 206);
        internal static Color Grey25 = Color.FromArgb(red: 191, green: 191, blue: 191); // White, Background 1, Darker 25%
    }
}

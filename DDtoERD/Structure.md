# Structure
Explanation of each file.

## Program.cs
* Console command executable
* Received path to downloaded DD and list of sheets to parse
* Calls SheetConfiguration to get the config for each sheet
* Has `ParseSheet()` method which provides the main 'turn DD sheet into DBDiagram.io text' functionality.

## SheetConfiguration.cs
* Class which describes the sheet columns and the skip conditions
	* Sheet columns: Indicating which column on the sheet contains which data
	* Skip conditions: Which formats mean to skip the row
  * Stop condition: (optional) at which point (before the end) to stop parsing the sheet
	* Required because sheets have minor differences
* Has static instances & a switch method to get each instance based on sheet name

## Conditions.cs (all static)
Used for SheetConfiguration - provides static instances of skip & stop conditions, allowing for multiple sheets to have the same (named) conditions
* Has static `SkipConditionLibrary`: collection of methods which act on a single cell. When the method returns true, do not parse the row.
  * IsNotGreen: Skip when neither cell fill nor font are green
  * IsRedFont: Skip when cell font is red
  * IsYellowFill: Skip when cell fill is yellow
  * IsOrangeFill: Skip when cell fill is orange
  * IsStrikethrough: Skip when
* Has static `StopConditionLibrary`: collection of methods which act on a row. When true, stop parsing the sheet. 
  * IsGreyLine: when the row is all grey fill and does not contain text, stop parsing the sheet

## DiagramObjects.cs
Provides `Table` and `Attribute` class structure to use when parsing a sheet.
* Table: A table in the database structure, read from a row on a sheet
* Attribute: A column that is part of a table, read from a row on a sheet
* Has methods in each class to format that instance into DBDiagram.io format

## RowParser.cs
Provides functionality to parse a row from a sheet.
* General `Parse<Column>()` methods
* Replaces text when parsing a cell (i.e. normalizes datatype)
* Does not format text into DBDiagram.io format.

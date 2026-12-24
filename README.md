# Excel-DD-to-ERD
For work. Turns our DD workbook into code that can be pasted into DBDiagram.io to visually model the current state. Sheets within the workbook have different structures.

## To configure for work
In order to make this function for the official DD, update:
* The switch case in `SheetConfiguration.GetConfiguration` and the static instances of `SheetConfiguration` below that


## Structure
`Program.cs`
* Console command executable
* Received path to downloaded DD and list of sheets to parse
* Calls SheetConfiguration to get the config for each sheet
* Calls SheetParser method to read each sheet and turn it into DBDiagram.io format
* Outputs text to user's clipboard

`SheetConfiguration.cs`
* Class which describes the sheet columns and the skip conditions
	* Sheet columns: Indicating which column on the sheet contains which data
	* Skip conditions: Which formats mean to skip the row
	* Required because sheets have minor differences
* Has static instances & a switch method to get each instance based on sheet name

`SheetParser.cs`
* Performs the bulk of the work
* Actually reads a sheet
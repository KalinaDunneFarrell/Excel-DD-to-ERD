# Excel-DD-to-ERD
For work. Turns our DD workbook into code that can be pasted into DBDiagram.io to visually model the current state. Sheets within the workbook have different structures.

## How to use
1. Download the DD (need it available on file system)
2. Run in command line
```
DDtoERD.exe "Arg1" "Arg2" "Arg3"
```
* Arg1: Path to the DD Excel file
* Arg2: List of sheets (as a single string) you want to parse
	* e.g. "core,operations,support"
* Arg3: Optional "true"/"false", defaults to false
	* True: Parse only rows which have green font or green text
	* False: Parse rows that are either green or plain text

## To configure for work
In order to make this function for the official DD, update:
* The switch case in `SheetConfiguration.GetConfiguration` and the static instances of `SheetConfiguration` below that

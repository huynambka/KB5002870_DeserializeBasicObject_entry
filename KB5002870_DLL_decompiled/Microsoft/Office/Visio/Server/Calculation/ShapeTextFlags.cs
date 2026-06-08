namespace Microsoft.Office.Visio.Server.Calculation;

internal enum ShapeTextFlags : byte
{
	ExtRaw = 0,
	ExtKeepDischy = 1,
	ExtNoFields = 2,
	ExtTab2Space = 4,
	ExtTab2Spaces = 8,
	ExtEol2Space = 0x10,
	ExtDumbQuote = 0x20,
	ExtOneWhite = 0x40
}

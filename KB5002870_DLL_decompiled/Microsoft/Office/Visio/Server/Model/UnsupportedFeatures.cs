namespace Microsoft.Office.Visio.Server.Model;

internal enum UnsupportedFeatures
{
	None = 0,
	LegacyInk = 1,
	ReviewerPage = 2,
	Macro = 4,
	Ole = 8,
	UnsupportedCellRecalc = 0x10
}

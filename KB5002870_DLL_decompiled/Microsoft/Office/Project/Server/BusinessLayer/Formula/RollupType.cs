namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal enum RollupType
{
	Maximum = 0,
	Minimum = 1,
	CountAll = 2,
	Sum = 3,
	Average = 4,
	AverageFirstSubLevel = 5,
	CountFirstSublevel = 6,
	CountNonSummary = 7,
	Formula = 9,
	None = 10,
	And = 11,
	Or = 12,
	AllOrNothing = 13
}

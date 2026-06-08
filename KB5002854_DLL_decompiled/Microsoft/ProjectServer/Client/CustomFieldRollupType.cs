namespace Microsoft.ProjectServer.Client;

public enum CustomFieldRollupType
{
	NotSpecified,
	Max,
	Min,
	Count,
	Sum,
	Average,
	AverageSublevel,
	CountSublevel,
	CountNonSummary,
	StdDev,
	Formula,
	None
}

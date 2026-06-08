using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "CEB33120-707B-4FD3-80EB-B1E68F255356")]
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

using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
[Serializable]
public enum ADSyncStatus : short
{
	NeverRun,
	PartialFail,
	Failed,
	InProgress,
	GroupNotFound,
	Succeeded
}

using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
[Serializable]
public enum SyncErrorSeverity
{
	DataChange,
	ItemSkipped,
	Critical
}

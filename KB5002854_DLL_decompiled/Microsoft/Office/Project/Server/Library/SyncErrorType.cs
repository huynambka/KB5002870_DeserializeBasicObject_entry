using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
[Serializable]
public enum SyncErrorType
{
	DateSwitch,
	RequiredCustomFieldNotSupplied,
	DataTruncation
}

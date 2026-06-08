using System;

namespace Microsoft.SharePoint.Portal.Infrastructure;

[Obsolete("This enum is obsolete.")]
internal enum LongRunningOperationStatus
{
	NotStarted,
	Running,
	Successful,
	Failed
}

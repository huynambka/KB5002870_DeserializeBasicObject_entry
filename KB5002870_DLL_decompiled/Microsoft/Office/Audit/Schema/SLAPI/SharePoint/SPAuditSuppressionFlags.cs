using System;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

[Flags]
internal enum SPAuditSuppressionFlags
{
	None = 0,
	SkipSharingPolicyAudit = 1,
	SkipSharingEventsAudit = 2,
	SkipFileAccessedAudit = 3
}

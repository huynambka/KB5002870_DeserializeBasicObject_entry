using System;

namespace Microsoft.SharePoint.Diagnostics;

[Flags]
public enum DiagnosticsDataCategories : long
{
	SqlQueries = 1L,
	SPRequests = 2L,
	ServiceCall = 4L,
	CriticalTrace = 8L,
	FileLevel = 0x10L,
	CurrentUser = 0x20L,
	WebPartEvents = 0x40L,
	VerboseTrace = 0x80L,
	CPU = 0x100L
}

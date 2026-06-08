using System;

namespace Microsoft.Office.Project.Server.Library;

[Flags]
public enum ValidationStore
{
	WorkingStore = 1,
	PublishedStore = 2,
	VersionsStore = 4,
	ReportingStore = 8,
	All = 0xFFFF
}

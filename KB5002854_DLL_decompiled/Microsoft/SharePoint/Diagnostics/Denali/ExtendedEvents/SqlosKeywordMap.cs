namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlosKeywordMap
{
	Process = 1,
	Scheduling = 2,
	Io = 4,
	Memory = 8,
	Exception = 0x10,
	Synchronization = 0x20
}

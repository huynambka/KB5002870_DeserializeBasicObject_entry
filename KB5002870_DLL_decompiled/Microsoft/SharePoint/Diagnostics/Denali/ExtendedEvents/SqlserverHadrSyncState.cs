namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrSyncState
{
	INVALID = 128,
	LAST = 12,
	LOG = 4,
	NOT = 1,
	NOTJOINED = 0,
	REDO = 8,
	SUSPENDED = 2
}

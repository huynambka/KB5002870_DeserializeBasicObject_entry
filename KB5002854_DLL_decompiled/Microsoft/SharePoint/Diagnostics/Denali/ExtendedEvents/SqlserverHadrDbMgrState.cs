namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrDbMgrState
{
	Created = 0,
	Invalid = 6,
	Started = 3,
	Starting = 1,
	Stopped = 5,
	Stopping = 4,
	Undo = 2
}

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverDatabaseState
{
	Emergency = 5,
	LastAvailableState = 7,
	Offline = 6,
	Online = 0,
	Recovering = 2,
	RecoveryPending = 3,
	Restoring = 1,
	Suspect = 4
}

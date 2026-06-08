namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverAvailabilityReplicaState
{
	COUNT = 6,
	NOTAVAILABLE = 5,
	PRIMARYNORMAL = 3,
	PRIMARYPENDING = 2,
	RESOLVINGNORMAL = 0,
	RESOLVINGPENDINGFAILOVER = 1,
	SECONDARYNORMAL = 4
}

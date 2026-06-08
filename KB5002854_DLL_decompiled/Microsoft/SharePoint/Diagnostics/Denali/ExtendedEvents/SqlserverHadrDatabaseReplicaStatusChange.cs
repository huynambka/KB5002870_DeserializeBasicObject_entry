namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrDatabaseReplicaStatusChange
{
	RemoveForDisjoin = 0,
	RemoveForJoinError = 1,
	ResumeReplica = 7,
	StartReplica = 2,
	StartScan = 4,
	StopReplica = 3,
	StopScan = 5,
	SuspendReplica = 6
}

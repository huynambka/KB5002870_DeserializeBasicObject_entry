namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrClusterResourceState
{
	ClusterResourceFailed = 4,
	ClusterResourceInherited = 0,
	ClusterResourceInitializing = 1,
	ClusterResourceOffline = 3,
	ClusterResourceOfflinePending = 130,
	ClusterResourceOnline = 2,
	ClusterResourceOnlinePending = 129,
	ClusterResourcePending = 128,
	ClusterResourceStateUnknown = -1
}

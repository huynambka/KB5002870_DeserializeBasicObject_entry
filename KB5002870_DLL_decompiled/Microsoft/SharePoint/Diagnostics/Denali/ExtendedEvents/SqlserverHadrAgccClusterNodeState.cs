namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrAgccClusterNodeState
{
	ClusterNodeDown = 1,
	ClusterNodeJoining = 3,
	ClusterNodePaused = 2,
	ClusterNodeStateUnknown = -1,
	ClusterNodeUp = 0
}

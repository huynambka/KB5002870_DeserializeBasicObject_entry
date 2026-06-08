namespace Microsoft.Office.Server.Search.Administration;

internal enum PartitionMoveJobState
{
	WaitingForJob,
	WaitingForDeleteJob,
	Executing,
	Stopping,
	Complete
}

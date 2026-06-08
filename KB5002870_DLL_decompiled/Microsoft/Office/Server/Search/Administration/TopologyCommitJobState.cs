namespace Microsoft.Office.Server.Search.Administration;

internal enum TopologyCommitJobState
{
	Inactive,
	Running,
	Finished,
	Failed,
	Canceling,
	Canceled,
	FailedCancel
}

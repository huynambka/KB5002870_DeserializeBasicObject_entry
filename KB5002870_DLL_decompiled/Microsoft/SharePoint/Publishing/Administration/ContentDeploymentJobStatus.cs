namespace Microsoft.SharePoint.Publishing.Administration;

public enum ContentDeploymentJobStatus
{
	NotAvailable,
	Success,
	Failure,
	Cancelled,
	ExportInProgress,
	TransferInProgress,
	ImportInProgress,
	TestSuccess,
	TestFailure,
	TestExporting,
	Preparing,
	CancelInProgress,
	ImportPreparing,
	ImportTimedOut
}

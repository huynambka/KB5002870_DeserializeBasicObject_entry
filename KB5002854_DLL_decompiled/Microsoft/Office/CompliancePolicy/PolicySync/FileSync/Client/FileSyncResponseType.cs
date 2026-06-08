namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

public enum FileSyncResponseType
{
	Failed,
	FileNotModified,
	InvalidFile,
	NewFileAvailable,
	OperationCancelled,
	TenantNotFound,
	FileNotFound,
	AuthFailed
}

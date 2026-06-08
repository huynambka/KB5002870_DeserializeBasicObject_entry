namespace Microsoft.AnalysisServices.Streaming.Azure;

public enum ErrorCode
{
	LoadDatabaseFailure = 100,
	ResolveDatabaseFailure,
	CloneDatabaseFailure,
	DeleteDatabaseFailure,
	FetchDatabaseFailure,
	ImageLoadFailure,
	InternalErrorPendingItemCreation,
	LoadDatabaseTimeout,
	CloneDatabaseTimeout,
	CloneDatabaseFailueParentNotAvailable,
	GetAsdbAccessTokenFailure,
	ConnectDatabaseFailure,
	VirtualServerFetchFailure,
	GetLicensingRequirementFailure
}

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal enum ImportPhase
{
	Full = 1,
	Incremental = 2,
	None = 0,
	PostSyncOperations = 5,
	Retry = 3,
	SynchronizationPostProcessing = 4
}

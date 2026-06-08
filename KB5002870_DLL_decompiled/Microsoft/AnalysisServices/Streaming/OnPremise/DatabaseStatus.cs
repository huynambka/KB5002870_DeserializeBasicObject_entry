namespace Microsoft.AnalysisServices.Streaming.OnPremise;

internal enum DatabaseStatus
{
	Uninitialized,
	Initializing,
	Online,
	Deleting,
	Offline
}

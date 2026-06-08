namespace Microsoft.AnalysisServices;

internal enum AggregationDesignState
{
	Available,
	Initializing,
	Initialized,
	Finalizing,
	Finalized,
	Cancelled
}

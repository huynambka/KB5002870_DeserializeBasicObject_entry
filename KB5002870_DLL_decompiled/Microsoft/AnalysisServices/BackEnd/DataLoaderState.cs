namespace Microsoft.AnalysisServices.BackEnd;

internal enum DataLoaderState
{
	Ready,
	Started,
	Finished,
	Canceling,
	Canceled
}

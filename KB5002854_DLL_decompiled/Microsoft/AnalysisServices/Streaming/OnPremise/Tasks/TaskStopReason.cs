namespace Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

internal enum TaskStopReason
{
	NotStopped,
	Completed,
	Cancelled,
	Aborted
}

namespace Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

internal enum TaskState
{
	None,
	Unscheduled,
	Pending,
	Running,
	Stopped
}

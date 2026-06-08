namespace Microsoft.AnalysisServices.BackEnd;

public enum ProgressStatus
{
	Ready,
	InProgress,
	Completed,
	Canceling,
	Canceled,
	Failed
}

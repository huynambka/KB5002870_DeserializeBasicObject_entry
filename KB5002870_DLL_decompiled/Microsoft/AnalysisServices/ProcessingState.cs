namespace Microsoft.AnalysisServices;

public enum ProcessingState
{
	Unprocessed,
	Processed,
	InvalidExpression,
	CalculationError,
	DependencyError
}

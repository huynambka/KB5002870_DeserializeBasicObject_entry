namespace Microsoft.AnalysisServices.Tabular;

public enum ObjectState
{
	Ready = 1,
	NoData = 3,
	CalculationNeeded = 4,
	SemanticError = 5,
	EvaluationError = 6,
	DependencyError = 7,
	Incomplete = 8
}

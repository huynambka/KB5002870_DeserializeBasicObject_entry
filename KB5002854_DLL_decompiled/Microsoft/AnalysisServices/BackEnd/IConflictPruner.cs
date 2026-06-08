namespace Microsoft.AnalysisServices.BackEnd;

internal interface IConflictPruner
{
	void AddExistingGraphEdge(IGraphEdge edge);

	bool ShouldPrune(IGraphEdge edge);

	bool ShouldPrune(IGraphEdge edge, out IGraphEdge[] conflicts);
}

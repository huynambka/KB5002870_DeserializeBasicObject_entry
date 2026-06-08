namespace Microsoft.AnalysisServices.BackEnd;

internal interface ILocalPruner
{
	bool ShouldPrune(RelationshipCandidate candidate);
}

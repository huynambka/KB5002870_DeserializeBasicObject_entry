namespace Microsoft.AnalysisServices.BackEnd;

internal interface IApproximateRelationshipPolicy
{
	long GetMaxViolationsAllowed(RelationshipCandidate candidate);
}

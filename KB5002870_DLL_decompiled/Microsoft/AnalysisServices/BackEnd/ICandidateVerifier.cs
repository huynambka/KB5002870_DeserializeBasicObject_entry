namespace Microsoft.AnalysisServices.BackEnd;

internal interface ICandidateVerifier
{
	bool VerifyCandidate(RelationshipCandidate candidate);
}

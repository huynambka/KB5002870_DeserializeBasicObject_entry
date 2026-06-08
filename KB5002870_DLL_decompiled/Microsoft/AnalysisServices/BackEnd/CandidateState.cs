namespace Microsoft.AnalysisServices.BackEnd;

internal enum CandidateState
{
	ToBeVerified,
	VerifiedTrue,
	VerifiedFalse,
	Pruned,
	FinalTrue
}

namespace Microsoft.AnalysisServices.BackEnd;

internal enum ConflictCasePruningAction
{
	DoNotPrune,
	PruneAlways,
	PruneWhenScoreIsMuchLower
}

namespace Microsoft.AnalysisServices.BackEnd;

internal interface ILocalRanker
{
	void RankCandidate(ColumnHelperObject fromColumn, ColumnHelperObject toColumn, out double score, out LocalFeatures features);
}

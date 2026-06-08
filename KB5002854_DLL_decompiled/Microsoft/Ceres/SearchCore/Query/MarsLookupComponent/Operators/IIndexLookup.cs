namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

public interface IIndexLookup
{
	string QueryTreeFieldName { get; }

	string TrimHitsFieldName { get; }

	string TrimOffsetFieldName { get; }

	string RankingModelIdFieldName { get; }

	string TermStatisticsFieldName { get; }

	string SortFieldName { get; }

	string ResultOutputLabel { get; }
}

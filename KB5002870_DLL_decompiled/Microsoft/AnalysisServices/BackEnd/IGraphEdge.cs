namespace Microsoft.AnalysisServices.BackEnd;

internal interface IGraphEdge
{
	TableHelperObject FromTable { get; }

	ColumnHelperObject FromColumn { get; }

	TableHelperObject ToTable { get; }

	ColumnHelperObject ToColumn { get; }

	bool IsDataContainmentSufficient { get; }

	double LocalScore { get; }

	bool IsValid { get; }

	bool IsDeclared { get; }
}

namespace Microsoft.AnalysisServices.BackEnd;

internal struct ColumnPair
{
	private ColumnHelperObject _fromColumn;

	private ColumnHelperObject _toColumn;

	internal ColumnHelperObject FromColumn => _fromColumn;

	internal ColumnHelperObject ToColumn => _toColumn;

	internal ColumnPair(ColumnHelperObject fromColumn, ColumnHelperObject toColumn)
	{
		_fromColumn = fromColumn;
		_toColumn = toColumn;
	}
}

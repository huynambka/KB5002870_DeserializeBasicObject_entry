namespace Microsoft.AnalysisServices.BackEnd;

internal interface ICandidateGenerationSimpleTests
{
	bool TestToColumn(ColumnHelperObject toColumn);

	bool TestTablePair(TableHelperObject fromTable, TableHelperObject toTable);

	bool TestColumnPair(ColumnHelperObject fromColumn, ColumnHelperObject toColumn);
}

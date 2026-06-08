namespace Microsoft.AnalysisServices.BackEnd;

internal interface IDataFactorPolicy
{
	bool IsDataContainmentSufficient(ColumnHelperObject fromColumn, ColumnHelperObject toColumn);

	double AdjustScore(double rawScore);
}

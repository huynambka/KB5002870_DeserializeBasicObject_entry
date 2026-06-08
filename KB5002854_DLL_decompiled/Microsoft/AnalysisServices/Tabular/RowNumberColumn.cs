namespace Microsoft.AnalysisServices.Tabular;

public class RowNumberColumn : Column
{
	private void OnAfterConstructor()
	{
		base.Type = ColumnType.RowNumber;
	}

	internal RowNumberColumn()
	{
		OnAfterConstructor();
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new RowNumberColumn();
	}
}

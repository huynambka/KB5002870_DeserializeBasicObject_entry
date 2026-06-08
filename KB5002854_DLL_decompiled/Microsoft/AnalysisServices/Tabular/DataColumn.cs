namespace Microsoft.AnalysisServices.Tabular;

public class DataColumn : Column
{
	public new string SourceColumn
	{
		get
		{
			return base.SourceColumn;
		}
		set
		{
			base.SourceColumn = value;
		}
	}

	private void OnAfterConstructor()
	{
		base.Type = ColumnType.Data;
	}

	public DataColumn()
	{
		OnAfterConstructor();
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new DataColumn();
	}
}

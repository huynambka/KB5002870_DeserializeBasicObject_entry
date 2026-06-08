namespace Microsoft.AnalysisServices.BackEnd;

internal class ImplicitFormatInformationProvider : IFormatInformationProvider
{
	private DataModelingSandbox sandbox;

	private string tableName;

	private string columnName;

	public static ImplicitFormatInformationProvider CreateIfNeeded(DataModelingSandbox sandbox, string tableName, string columnName, DAXAggregation aggregationType)
	{
		switch (aggregationType)
		{
		case DAXAggregation.Sum:
		case DAXAggregation.Count:
		case DAXAggregation.Average:
		case DAXAggregation.Max:
		case DAXAggregation.Min:
		case DAXAggregation.DistinctCount:
			return new ImplicitFormatInformationProvider(sandbox, tableName, columnName);
		default:
			return null;
		}
	}

	public ImplicitFormatInformationProvider(DataModelingSandbox sandbox, string tableName, string columnName)
	{
		this.sandbox = sandbox;
		this.tableName = tableName;
		this.columnName = columnName;
	}

	public FormatInformation GetFormatInformation()
	{
		try
		{
			if (!sandbox.Tables.ContainsName(tableName))
			{
				return null;
			}
			DataModelingTable dataModelingTable = sandbox.Tables[tableName];
			if (!dataModelingTable.Columns.ContainsName(columnName))
			{
				return null;
			}
			return DataModelingColumn.GetFormatInformationOrDefault(dataModelingTable.Columns[columnName]);
		}
		catch
		{
			return null;
		}
	}
}

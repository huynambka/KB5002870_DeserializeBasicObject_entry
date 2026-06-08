namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationalDataTableLight : IDataTableLight
{
	private string tableName;

	private string schemaName;

	private TableType dataTableType;

	private string friendlyName;

	public string TableName
	{
		get
		{
			return tableName;
		}
		set
		{
			tableName = value;
		}
	}

	public string SchemaName
	{
		get
		{
			return schemaName;
		}
		set
		{
			schemaName = value;
		}
	}

	public TableType DataTableType
	{
		get
		{
			return dataTableType;
		}
		set
		{
			dataTableType = value;
		}
	}

	public string FriendlyName
	{
		get
		{
			return friendlyName;
		}
		set
		{
			friendlyName = value;
		}
	}
}

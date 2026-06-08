namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationalForeignKey : IForeignKey
{
	private string fkTableSchema;

	private string fkTableName;

	private string fkColumnName;

	private string pkTableSchema;

	private string pkTableName;

	private string pkColumnName;

	public string FKTableSchema
	{
		get
		{
			return fkTableSchema;
		}
		set
		{
			fkTableSchema = value;
		}
	}

	public string FKTableName
	{
		get
		{
			return fkTableName;
		}
		set
		{
			fkTableName = value;
		}
	}

	public string FKColumnName
	{
		get
		{
			return fkColumnName;
		}
		set
		{
			fkColumnName = value;
		}
	}

	public string PKTableSchema
	{
		get
		{
			return pkTableSchema;
		}
		set
		{
			pkTableSchema = value;
		}
	}

	public string PKTableName
	{
		get
		{
			return pkTableName;
		}
		set
		{
			pkTableName = value;
		}
	}

	public string PKColumnName
	{
		get
		{
			return pkColumnName;
		}
		set
		{
			pkColumnName = value;
		}
	}
}

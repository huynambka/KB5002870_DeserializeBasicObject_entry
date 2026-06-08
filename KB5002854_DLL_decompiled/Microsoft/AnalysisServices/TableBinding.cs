using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("3632DD5A-AA46-4063-8312-26F0D9050B88")]
public sealed class TableBinding : TabularBinding
{
	private string dataSourceID;

	private string dbSchemaName;

	private string dbTableName;

	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string DataSourceID
	{
		get
		{
			return dataSourceID;
		}
		set
		{
			dataSourceID = Utils.Trim(value);
		}
	}

	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string DbSchemaName
	{
		get
		{
			return dbSchemaName;
		}
		set
		{
			dbSchemaName = Utils.Trim(value);
		}
	}

	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string DbTableName
	{
		get
		{
			return dbTableName;
		}
		set
		{
			dbTableName = Utils.Trim(value);
		}
	}

	public TableBinding()
	{
	}

	public TableBinding(string dataSourceId, string schema, string table)
	{
		DataSourceID = dataSourceId;
		DbSchemaName = schema;
		DbTableName = table;
	}

	public override Binding Clone()
	{
		return CopyTo(new TableBinding());
	}

	public TableBinding CopyTo(TableBinding obj)
	{
		CopyTo((TabularBinding)obj);
		obj.DataSourceID = DataSourceID;
		obj.DbTableName = DbTableName;
		obj.DbSchemaName = DbSchemaName;
		return obj;
	}
}

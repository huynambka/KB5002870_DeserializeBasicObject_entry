using System;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("98348686-8ACA-4EA8-B62D-77B5BE96176E")]
public sealed class TableNotification
{
	private string dbTableName;

	private string dbSchemaName;

	[XmlElement(IsNullable = false)]
	public string DbTableName
	{
		get
		{
			return dbTableName;
		}
		set
		{
			dbTableName = value;
		}
	}

	[XmlElement(IsNullable = false)]
	public string DbSchemaName
	{
		get
		{
			return dbSchemaName;
		}
		set
		{
			dbSchemaName = value;
		}
	}

	public TableNotification()
	{
	}

	public TableNotification(string dbTableName, string dbSchemaName)
	{
		DbTableName = dbTableName;
		DbSchemaName = dbSchemaName;
	}

	public TableNotification CopyTo(TableNotification obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		obj.DbTableName = DbTableName;
		obj.DbSchemaName = DbSchemaName;
		return obj;
	}

	public TableNotification Clone()
	{
		return CopyTo(new TableNotification());
	}
}

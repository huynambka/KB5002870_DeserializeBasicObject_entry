using System;
using System.Runtime.Serialization;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.Design.Schema;

namespace Microsoft.Office.Access.SharedClient;

[DataContract]
[Imported]
public class TableSchema
{
	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string TableName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public int ID { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string Version { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string PrimaryKey { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public FieldSchema[] Columns { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public FieldSchema[] ImportantColumns { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string[][] Constraints { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool HasExtendedAttributes { get; set; }

	public TableSchema()
	{
	}

	public TableSchema(Table table)
	{
		Init(table);
	}

	internal void Init(Table table)
	{
		TableName = table.Name;
		ID = table.ID;
		Version = table.Version;
		Columns = new FieldSchema[table.Columns.Count];
		int num = 0;
		foreach (Column value in table.Columns.Values)
		{
			Columns[num++] = new FieldSchema(value);
		}
	}
}

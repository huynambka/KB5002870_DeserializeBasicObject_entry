using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Server.UI;

[DataContract]
public class StaticFormBootstrap
{
	[DataMember(EmitDefaultValue = true)]
	public int FormType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public SharedDataBaseInfo DataBaseInfo { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public StaticControlInfo[] Controls { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public FieldSchema[] Fields { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int PageSize { get; set; }

	public StaticFormBootstrap(int formType, SharedDataBaseInfo dataBaseInfo, StaticControlInfo[] controls, FieldSchema[] fields, int pageSize)
	{
		DataBaseInfo = dataBaseInfo;
		Controls = controls;
		Fields = fields;
		FormType = formType;
		PageSize = pageSize;
	}

	public StaticFormBootstrap()
	{
	}
}

using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient;

[DataContract]
[Imported]
public class FormSchema
{
	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public int ID { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string Name { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string Version { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string Definition { get; set; }
}

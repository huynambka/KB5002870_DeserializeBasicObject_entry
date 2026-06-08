using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient.Logic;

[DataContract]
public class RuleMetaData
{
	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string Name { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public object Value { get; set; }
}

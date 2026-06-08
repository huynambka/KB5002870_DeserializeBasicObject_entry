using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient.Logic;

[DataContract]
[Imported]
public class Rule
{
	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public string Id { get; set; }

	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public RuleTrigger Trigger { get; set; }

	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public RuleAction Action { get; set; }

	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public bool IsAutoCreated { get; set; }

	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public bool IsHidden { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public RuleMetaData[] RuleMetaData { get; set; }
}

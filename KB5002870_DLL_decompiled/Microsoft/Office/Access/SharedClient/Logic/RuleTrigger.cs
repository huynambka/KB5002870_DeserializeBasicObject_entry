using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient.Logic;

[DataContract]
[Imported]
public class RuleTrigger
{
	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public TriggerType TriggerType { get; set; }

	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public ParameterValue[] ParameterValues { get; set; }

	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public RuleCondition[] Conditions { get; set; }
}

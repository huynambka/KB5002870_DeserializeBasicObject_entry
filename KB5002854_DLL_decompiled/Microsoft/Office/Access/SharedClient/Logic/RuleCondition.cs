using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient.Logic;

[DataContract]
[Imported]
public class RuleCondition
{
	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public string Left { get; set; }

	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public OperatorType Operator { get; set; }

	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public string Right { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool IsFieldSelectedAsRightOperand { get; set; }
}

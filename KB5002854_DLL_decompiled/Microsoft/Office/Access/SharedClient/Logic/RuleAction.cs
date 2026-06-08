using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient.Logic;

[DataContract]
[Imported]
public class RuleAction
{
	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public ActionType ActionType { get; set; }

	[DataMember]
	[IntrinsicProperty]
	[PreserveCase]
	public ParameterValue[] ParameterValues { get; set; }
}

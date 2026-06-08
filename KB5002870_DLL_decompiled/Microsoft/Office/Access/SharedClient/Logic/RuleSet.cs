using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient.Logic;

[DataContract]
[Imported]
public class RuleSet
{
	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public Rule[] Rules { get; set; }
}

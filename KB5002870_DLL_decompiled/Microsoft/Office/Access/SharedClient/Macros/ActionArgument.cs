using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient.Macros;

[DataContract]
public class ActionArgument
{
	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public string Name { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public string Value { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public ArgumentType ArgumentType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public Expression Expression { get; set; }

	public ActionArgument(string name, string value, ArgumentType type, Expression expression)
	{
		Name = name;
		Value = value;
		ArgumentType = type;
		Expression = expression;
	}
}

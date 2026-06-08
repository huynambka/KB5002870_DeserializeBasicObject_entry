using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Server.UI.Macros;

[DataContract]
public class ActionParameter
{
	[DataMember(EmitDefaultValue = true)]
	public string Name { get; set; }

	[DataMember(EmitDefaultValue = true)]
	public string Value { get; set; }

	[DataMember(EmitDefaultValue = true)]
	public ArgumentType Type { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Expression Expression { get; set; }

	public ActionParameter(string name, string value, ArgumentType type, Expression expression)
	{
		Name = name;
		Value = value;
		Type = type;
		Expression = expression;
	}
}

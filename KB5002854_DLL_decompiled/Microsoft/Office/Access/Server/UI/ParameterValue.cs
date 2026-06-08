using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Server.UI;

[DataContract]
public class ParameterValue
{
	[DataMember(EmitDefaultValue = false)]
	public string Name { get; set; }

	[DataMember(EmitDefaultValue = true)]
	public object Value { get; set; }

	public ParameterValue()
	{
	}

	public ParameterValue(string name, string value)
	{
		Name = name;
		Value = value;
	}
}

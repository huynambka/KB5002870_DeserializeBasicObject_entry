namespace Microsoft.OData;

public sealed class ODataEnumValue : ODataValue
{
	public string Value { get; private set; }

	public string TypeName { get; private set; }

	public ODataEnumValue(string value)
	{
		Value = value;
		TypeName = null;
	}

	public ODataEnumValue(string value, string typeName)
	{
		Value = value;
		TypeName = typeName;
	}
}

using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.Design;

public sealed class ApplicationPropertyValue
{
	[XmlAttribute]
	public string Name { get; set; }

	[XmlAttribute]
	public string Value { get; set; }

	public ApplicationPropertyValue()
	{
	}

	public ApplicationPropertyValue(string name, string val)
	{
		Name = name;
		Value = val;
	}
}

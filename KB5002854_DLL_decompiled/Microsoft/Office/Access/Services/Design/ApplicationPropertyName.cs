using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.Design;

public sealed class ApplicationPropertyName
{
	[XmlAttribute]
	public string Name { get; set; }

	public ApplicationPropertyName()
	{
	}

	public ApplicationPropertyName(string name)
	{
		Name = name;
	}
}

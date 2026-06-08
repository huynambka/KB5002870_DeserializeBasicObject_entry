using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public sealed class AppProperty
{
	[DataMember]
	[XmlAttribute]
	public string Name { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Value { get; set; }

	public AppProperty()
	{
	}

	internal AppProperty(string name, string value)
	{
		Name = name;
		Value = value;
	}
}

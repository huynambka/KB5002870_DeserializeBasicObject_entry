using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public sealed class ParameterObject
{
	[DataMember]
	[XmlAttribute]
	public string Name { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Description { get; set; }

	[DataMember]
	[XmlAttribute]
	public AccessObjectType ObjectType { get; set; }

	public XmlNode Body { get; set; }

	[DataMember]
	private string BodyString
	{
		get
		{
			return XmlUtilities.GetStringFromXmlNode(Body);
		}
		set
		{
			Body = XmlUtilities.GetXmlNodeFromString(value);
		}
	}

	public ParameterObject()
	{
	}

	internal ParameterObject(string name, string description, AccessObjectType objectType, XmlNode body)
	{
		Name = name;
		Description = description;
		ObjectType = objectType;
		Body = body;
	}
}

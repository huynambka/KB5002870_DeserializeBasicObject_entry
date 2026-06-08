using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class UpdateParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public int ID { get; set; }

	[DataMember]
	[XmlAttribute]
	public string ObjectVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Description { get; set; }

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

	[DataMember]
	public ObjectIdentityList KnownObjects { get; set; }

	[DataMember]
	public ObjectIdentityList OpenObjects { get; set; }

	public UpdateParameters()
	{
	}

	internal UpdateParameters(string protocolVersion, int id, string objectVersion, string description, XmlNode body, List<AccessObjectIdentity> knownObjects, List<AccessObjectIdentity> openObjects)
	{
		ProtocolVersion = protocolVersion;
		ID = id;
		ObjectVersion = objectVersion;
		Description = description;
		Body = body;
		KnownObjects = new ObjectIdentityList(knownObjects);
		OpenObjects = new ObjectIdentityList(openObjects);
	}
}

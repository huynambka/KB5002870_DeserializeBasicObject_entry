using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class RenameParameters : ServiceParameters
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
	public string Name { get; set; }

	[DataMember]
	public ObjectIdentityList KnownObjects { get; set; }

	[DataMember]
	public ObjectIdentityList OpenObjects { get; set; }

	public RenameParameters()
	{
	}

	public RenameParameters(List<AccessObjectIdentity> knownObjects, List<AccessObjectIdentity> openObjects)
	{
		KnownObjects = new ObjectIdentityList(knownObjects);
		OpenObjects = new ObjectIdentityList(openObjects);
	}
}

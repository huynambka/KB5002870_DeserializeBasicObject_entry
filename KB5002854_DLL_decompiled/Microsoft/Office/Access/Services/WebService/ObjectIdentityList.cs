using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class ObjectIdentityList
{
	[DataMember]
	[XmlElement("ObjectIdentity")]
	public List<AccessObjectIdentity> ObjectIdentities { get; set; }

	public ObjectIdentityList()
	{
	}

	public ObjectIdentityList(List<AccessObjectIdentity> knownObjects)
	{
		ObjectIdentities = knownObjects;
	}
}

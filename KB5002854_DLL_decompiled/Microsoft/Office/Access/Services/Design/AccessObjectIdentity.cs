using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.Design;

[DataContract]
public sealed class AccessObjectIdentity
{
	[DataMember]
	[XmlAttribute]
	public int ID { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Version { get; set; }

	public AccessObjectIdentity()
	{
	}

	public AccessObjectIdentity(int id, string version)
	{
		ID = id;
		Version = version;
	}
}

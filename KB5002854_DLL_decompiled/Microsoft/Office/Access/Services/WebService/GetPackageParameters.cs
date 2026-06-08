using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetPackageParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public string PackageId { get; set; }

	public GetPackageParameters()
	{
	}

	internal GetPackageParameters(string protocolVersion, string packageId)
	{
		ProtocolVersion = protocolVersion;
		PackageId = packageId;
	}
}

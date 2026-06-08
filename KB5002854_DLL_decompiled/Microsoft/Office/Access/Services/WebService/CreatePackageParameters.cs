using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class CreatePackageParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Title { get; set; }

	[DataMember]
	[XmlAttribute]
	public bool Data { get; set; }

	[DataMember]
	[XmlAttribute]
	public string AppVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public bool IsLocked { get; set; }

	[DataMember]
	[XmlAttribute]
	public PackagingOption Option { get; set; }

	public CreatePackageParameters()
	{
	}

	internal CreatePackageParameters(string protocolVersion, string title, bool data, bool isLocked, PackagingOption option, string appVersion)
	{
		Title = title;
		Data = data;
		ProtocolVersion = protocolVersion;
		IsLocked = isLocked;
		Option = option;
		AppVersion = appVersion;
	}
}

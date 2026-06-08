using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class CreateAppResult : ServiceResult
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	public string ApplicationUrl { get; set; }

	[DataMember]
	[XmlAttribute]
	public string AlternateUrl { get; set; }

	[DataMember]
	[XmlAttribute("ApplicationCulture")]
	public string Culture { get; set; }

	[DataMember]
	[XmlAttribute]
	public string DatabaseName { get; set; }

	[DataMember]
	[XmlAttribute]
	public string DataServerName { get; set; }

	[DataMember]
	[XmlAttribute]
	public string RequestIPAddress { get; set; }

	[DataMember]
	[XmlAttribute]
	public bool IsFirewallRestricted { get; set; }

	[DataMember]
	[XmlAttribute]
	public bool IsDataConnectivitySupported { get; set; }

	[DataMember]
	[XmlAttribute]
	public bool IsSendEmailSupported { get; set; }

	[DataMember]
	[XmlAttribute]
	public string PackageAppTitle { get; set; }

	[DataMember]
	[XmlAttribute]
	public string PackageAppVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public bool PackageIsLocked { get; set; }

	public CreateAppResult()
	{
	}

	internal CreateAppResult(string protocolVersion, string applicationUrl)
	{
		ProtocolVersion = protocolVersion;
		ApplicationUrl = applicationUrl;
	}
}

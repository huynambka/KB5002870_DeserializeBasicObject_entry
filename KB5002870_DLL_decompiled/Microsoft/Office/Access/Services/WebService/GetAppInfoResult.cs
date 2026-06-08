using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Database;

namespace Microsoft.Office.Access.Services.WebService;

[CLSCompliant(false)]
[DataContract]
public class GetAppInfoResult : ServiceResult
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Name { get; set; }

	[DataMember]
	[XmlAttribute]
	public string AlternateUrl { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Title { get; set; }

	[DataMember]
	[XmlAttribute]
	public string DatabaseName { get; set; }

	[DataMember]
	[XmlAttribute]
	public string DataServerName { get; set; }

	[DataMember]
	[XmlAttribute("ApplicationCulture")]
	public string Culture { get; set; }

	[DataMember]
	public CollationInfo Collation { get; set; }

	[DataMember]
	[XmlAttribute]
	public string RequestIPAddress { get; set; }

	[DataMember]
	[XmlAttribute]
	public bool IsDataMacroTracingOn { get; set; }

	[DataMember]
	[XmlAttribute]
	public bool IsUserConnectionAllowed { get; set; }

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

	[DataMember]
	public AccessObjectList NewObjects { get; set; }

	[DataMember]
	public AccessObjectList UpdatedObjects { get; set; }

	[DataMember]
	public IDList DeletedObjects { get; set; }
}

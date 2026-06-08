using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetLinkedTableInformationParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public Guid ListID { get; set; }

	[DataMember]
	[XmlAttribute]
	public string SiteUrl { get; set; }
}

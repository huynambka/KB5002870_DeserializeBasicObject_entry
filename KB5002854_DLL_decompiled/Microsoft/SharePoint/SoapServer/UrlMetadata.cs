using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlRoot(ElementName = "UrlMetadata")]
public class UrlMetadata : SoapHeader
{
	[XmlAttribute(AttributeName = "IsResourcePath")]
	public bool IsResourcePath { get; set; }
}

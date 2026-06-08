using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(TypeName = "CopyResult")]
public class CopyResult
{
	[XmlAttribute]
	public CopyErrorCode ErrorCode;

	[XmlAttribute]
	public string ErrorMessage;

	[XmlAttribute]
	public string DestinationUrl;
}

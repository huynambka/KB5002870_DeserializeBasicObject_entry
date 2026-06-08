using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(TypeName = "CopyErrorCode")]
public enum CopyErrorCode
{
	Success,
	DestinationInvalid,
	DestinationMWS,
	SourceInvalid,
	DestinationCheckedOut,
	InvalidUrl,
	Unknown
}

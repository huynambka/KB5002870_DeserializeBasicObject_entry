using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/2002/1/alerts/")]
public enum ErrorType
{
	None,
	AccessDenied,
	ServerError,
	TooManyErrors
}

using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/2002/1/alerts/")]
public struct DeleteFailure
{
	public string ID;

	public ErrorType Error;
}

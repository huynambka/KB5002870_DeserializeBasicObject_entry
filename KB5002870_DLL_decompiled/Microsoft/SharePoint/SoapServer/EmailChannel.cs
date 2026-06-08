using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/2002/1/alerts/")]
public class EmailChannel : DeliveryChannel
{
	public string Frequency;

	public string Address;
}

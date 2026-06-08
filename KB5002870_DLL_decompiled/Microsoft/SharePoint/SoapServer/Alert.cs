using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/2002/1/alerts/")]
public struct Alert
{
	public string Id;

	public string Title;

	public bool Active;

	public string EventType;

	public string AlertForTitle;

	public string AlertForUrl;

	public string EditAlertUrl;

	public DeliveryChannel[] DeliveryChannels;
}

using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlInclude(typeof(Alert))]
[XmlInclude(typeof(AlertInfo))]
[XmlInclude(typeof(DeleteFailure))]
[XmlInclude(typeof(DeliveryChannel))]
[XmlInclude(typeof(EmailChannel))]
[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/2002/1/alerts/")]
public abstract class DeliveryChannel
{
}

using System.CodeDom.Compiler;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[GeneratedCode("wsdl", "2.0.50727.42")]
[WebServiceBinding(Name = "NotificationServiceBinding", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
[XmlInclude(typeof(AttachmentType))]
[XmlInclude(typeof(BaseEmailAddressType))]
[XmlInclude(typeof(BaseFolderIdType))]
[XmlInclude(typeof(BaseFolderType))]
[XmlInclude(typeof(BaseItemIdType))]
[XmlInclude(typeof(BaseResponseMessageType))]
[XmlInclude(typeof(RecurrencePatternBaseType))]
[XmlInclude(typeof(RecurrenceRangeBaseType))]
public interface INotificationServiceBinding
{
	[SoapDocumentMethod("http://schemas.microsoft.com/exchange/services/2006/messages/SendNotification", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[WebMethod]
	[return: XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	SendNotificationResultType SendNotification([XmlElement("SendNotification", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")] SendNotificationResponseType SendNotification1);
}

using System.CodeDom.Compiler;
using System.ServiceModel;

namespace Microsoft.Office.Project.Server.Interfaces;

[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[ServiceContract(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", ConfigurationName = "Microsoft.Office.Project.Server.Interfaces.NotificationServicePortType")]
public interface NotificationServicePortType
{
	[OperationContract(Action = "http://schemas.microsoft.com/exchange/services/2006/messages/SendNotification", ReplyAction = "*")]
	[ServiceKnownType(typeof(AttachmentType))]
	[ServiceKnownType(typeof(BaseEmailAddressType))]
	[ServiceKnownType(typeof(BaseFolderIdType))]
	[ServiceKnownType(typeof(BaseFolderType))]
	[ServiceKnownType(typeof(BaseItemIdType))]
	[ServiceKnownType(typeof(BaseResponseMessageType))]
	[ServiceKnownType(typeof(RecurrencePatternBaseType))]
	[ServiceKnownType(typeof(RecurrenceRangeBaseType))]
	[XmlSerializerFormat]
	SendNotificationResponse SendNotification(SendNotificationRequest request);
}

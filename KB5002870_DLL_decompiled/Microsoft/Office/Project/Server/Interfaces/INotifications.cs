using System.ServiceModel;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Notifications/", Name = "Notifications")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface INotifications
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Notifications/UpdateAlertSubscriptions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Notifications/UpdateAlertSubscriptionsResponse")]
	void UpdateAlertSubscriptions(AlertSubscriptionInfoDataSet subscriptionDataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Notifications/ReadAlertSubscriptions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Notifications/ReadAlertSubscriptionsResponse")]
	AlertSubscriptionInfoDataSet ReadAlertSubscriptions();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Notifications/UpdateReminderSubscriptions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Notifications/UpdateReminderSubscriptionsResponse")]
	void UpdateReminderSubscriptions(ReminderSubscriptionInfoDataSet subscriptionDataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Notifications/ReadReminderSubscriptions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Notifications/ReadReminderSubscriptionsResponse")]
	ReminderSubscriptionInfoDataSet ReadReminderSubscriptions();
}

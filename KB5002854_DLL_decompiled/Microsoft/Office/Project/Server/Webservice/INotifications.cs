using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("Notifications")]
public interface INotifications
{
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Set the alert subscription info for the current user", true, new string[] { "ManagePersonalNotifications", "ManageResourceNotifications" })]
	void UpdateAlertSubscriptions(AlertSubscriptionInfoDataSet subscriptionDataset);

	[PSIWebMethod("Determine the alert subscription info for the current user", true, new string[] { "ManagePersonalNotifications", "ManageResourceNotifications" }, IsReadOnlySafeMethod = true)]
	AlertSubscriptionInfoDataSet ReadAlertSubscriptions();

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Sets the reminder subscription info for the current user", true, new string[] { "ManagePersonalNotifications", "ManageResourceNotifications" })]
	void UpdateReminderSubscriptions(ReminderSubscriptionInfoDataSet subscriptionDataset);

	[PSIWebMethod("Determine the reminder subscription info for the current user", true, new string[] { "ManagePersonalNotifications", "ManageResourceNotifications" }, IsReadOnlySafeMethod = true)]
	ReminderSubscriptionInfoDataSet ReadReminderSubscriptions();
}

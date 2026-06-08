using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class BusinessSubscriptionContants
{
	internal static string EntityNotificationWeb = "EntityNotificationWeb";

	internal static string CallbackTypesSchemaFile = "TEMPLATE\\XML\\notificationcallbacktypes.xml";

	internal static string NotificationUrlEndFormat = "/_vti_bin/client.svc/web/ProcessExternalNotification?{0}={1}";

	internal static int NotificationContextMaxLength = 255;

	internal static int CallbackUrlMaxLength = 2048;

	internal static readonly string BusinessNotifications = "BusinessNotifications";

	internal static readonly string CallbackTypes = "CallbackTypes";

	internal static readonly string CallbackType = "CallbackType";

	internal static readonly string Name = "Name";

	internal static readonly string NotificationProcessor = "NotificationProcessor";

	internal static readonly string SubscriptionStore = "SubscriptionStore";
}

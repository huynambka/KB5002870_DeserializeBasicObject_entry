using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003854 RID: 14420
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class BusinessSubscriptionContants
	{
		// Token: 0x0401AF8C RID: 110476
		internal static string EntityNotificationWeb = "EntityNotificationWeb";

		// Token: 0x0401AF8D RID: 110477
		internal static string CallbackTypesSchemaFile = "TEMPLATE\\XML\\notificationcallbacktypes.xml";

		// Token: 0x0401AF8E RID: 110478
		internal static string NotificationUrlEndFormat = "/_vti_bin/client.svc/web/ProcessExternalNotification?{0}={1}";

		// Token: 0x0401AF8F RID: 110479
		internal static int NotificationContextMaxLength = 255;

		// Token: 0x0401AF90 RID: 110480
		internal static int CallbackUrlMaxLength = 2048;

		// Token: 0x0401AF91 RID: 110481
		internal static readonly string BusinessNotifications = "BusinessNotifications";

		// Token: 0x0401AF92 RID: 110482
		internal static readonly string CallbackTypes = "CallbackTypes";

		// Token: 0x0401AF93 RID: 110483
		internal static readonly string CallbackType = "CallbackType";

		// Token: 0x0401AF94 RID: 110484
		internal static readonly string Name = "Name";

		// Token: 0x0401AF95 RID: 110485
		internal static readonly string NotificationProcessor = "NotificationProcessor";

		// Token: 0x0401AF96 RID: 110486
		internal static readonly string SubscriptionStore = "SubscriptionStore";
	}
}

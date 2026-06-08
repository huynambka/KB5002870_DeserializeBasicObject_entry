using System;
using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class EngagementRequestReminderNotificationComponentData : NotificationComponent
{
	public EngagementRequestReminderNotificationComponentData(Guid recipientResourceUid, IPlatformContext platformContext, NotificationTestData notificationTestData, Guid notificationTypeUid, DataRow reminderDataRow)
		: base(notificationTestData, recipientResourceUid, platformContext, notificationTypeUid, Notification.ReminderEmailUidEngagementRequest, "", Notifications.GetReminderHeaderName(platformContext, notificationTypeUid, Notification.ReminderOriginType.SelfReminder), "EngagementRequestReminderItem")
	{
		base.Item.AddStringItemValue("ResourceUID", NotificationData.DBValueToString(reminderDataRow["ResourceUID"]));
		base.Item.AddStringItemValue("TeamMemberName", NotificationData.DBValueToString(reminderDataRow["TeamMemberName"]));
		base.Item.AddStringItemValue("ProjectName", NotificationData.DBValueToString(reminderDataRow["ProjectName"]));
		base.Item.AddDateItemValue("EngagementStart", NotificationData.DBValueToDateTime(reminderDataRow["EngagementStart"]), DateFormatType.LongDate);
		base.Item.AddDateItemValue("EngagementFinish", NotificationData.DBValueToDateTime(reminderDataRow["EngagementFinish"]), DateFormatType.LongDate);
		base.Item.AddStringItemValue("EngagementName", NotificationData.DBValueToString(reminderDataRow["EngagementName"]));
	}
}

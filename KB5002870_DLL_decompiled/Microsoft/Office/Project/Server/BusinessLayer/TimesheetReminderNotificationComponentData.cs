using System;
using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetReminderNotificationComponentData : NotificationComponent
{
	public TimesheetReminderNotificationComponentData(Guid recipientResourceUid, IPlatformContext platformContext, NotificationTestData notificationTestData, Guid notificationTypeUid, DataRow reminderDataRow)
		: base(notificationTestData, recipientResourceUid, platformContext, notificationTypeUid, Notification.ReminderEmailUidTimesheet, "", Notifications.GetReminderHeaderName(platformContext, notificationTypeUid, Notification.ReminderOriginType.SelfReminder), "TimesheetReminderItem")
	{
		base.Item.AddStringItemValue("ResourceUID", NotificationData.DBValueToString(reminderDataRow["ResourceUID"]));
		base.Item.AddStringItemValue("PeriodUID", NotificationData.DBValueToString(reminderDataRow["PeriodUID"]));
		base.Item.AddDateItemValue("PeriodStart", NotificationData.DBValueToDateTime(reminderDataRow["PeriodStart"]), DateFormatType.LongDate);
		base.Item.AddDateItemValue("PeriodFinish", NotificationData.DBValueToDateTime(reminderDataRow["PeriodFinish"]), DateFormatType.LongDate);
		base.Item.AddStringItemValue("ResourceName", NotificationData.DBValueToString(reminderDataRow["ResourceName"]));
	}
}

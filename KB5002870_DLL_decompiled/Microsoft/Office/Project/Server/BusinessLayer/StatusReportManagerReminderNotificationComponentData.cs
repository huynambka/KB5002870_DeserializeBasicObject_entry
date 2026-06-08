using System;
using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class StatusReportManagerReminderNotificationComponentData : NotificationComponent
{
	public StatusReportManagerReminderNotificationComponentData(Guid recipientResourceUid, IPlatformContext platformContext, NotificationTestData notificationTestData, Guid notificationTypeUid, Notification.ReminderOriginType reminderOrigin, DataRow reminderDataRow)
		: base(notificationTestData, recipientResourceUid, platformContext, notificationTypeUid, Notification.ReminderEmailUidStatusReport, "", Notifications.GetReminderHeaderName(platformContext, notificationTypeUid, reminderOrigin), "StatusReportManagerReminderItem")
	{
		base.Item.AddStringItemValue("ManagerUID", NotificationData.DBValueToString(reminderDataRow["ManagerUID"]));
		base.Item.AddStringItemValue("TeamMemberUID", NotificationData.DBValueToString(reminderDataRow["TeamMemberUID"]));
		base.Item.AddStringItemValue("RES_NAME", NotificationData.DBValueToString(reminderDataRow["RES_NAME"]));
		base.Item.AddStringItemValue("TeamMemberName", NotificationData.DBValueToString(reminderDataRow["TeamMemberName"]));
		base.Item.AddStringItemValue("RECIPIENT_TYPE", NotificationData.DBValueToString(reminderDataRow["RECIPIENT_TYPE"]));
		base.Item.AddStringItemValue("SR_UID", NotificationData.DBValueToString(reminderDataRow["SR_UID"]));
		base.Item.AddStringItemValue("SR_NAME", NotificationData.DBValueToString(reminderDataRow["SR_NAME"]));
		base.Item.AddDateItemValue("SR_RESP_PERIOD_START_DATE", NotificationData.DBValueToDateTime(reminderDataRow["SR_RESP_PERIOD_START_DATE"]), DateFormatType.LongDate);
		base.Item.AddDateItemValue("SR_RESP_PERIOD_FINISH_DATE", NotificationData.DBValueToDateTime(reminderDataRow["SR_RESP_PERIOD_FINISH_DATE"]), DateFormatType.LongDate);
		base.Item.AddStringItemValue("ReminderOriginType", reminderOrigin.ToString());
	}
}

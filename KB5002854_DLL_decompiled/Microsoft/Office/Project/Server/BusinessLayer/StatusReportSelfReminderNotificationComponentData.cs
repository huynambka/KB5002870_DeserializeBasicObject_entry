using System;
using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class StatusReportSelfReminderNotificationComponentData : NotificationComponent
{
	public StatusReportSelfReminderNotificationComponentData(Guid recipientResourceUid, IPlatformContext platformContext, NotificationTestData notificationTestData, Guid notificationTypeUid, DataRow reminderDataRow)
		: base(notificationTestData, recipientResourceUid, platformContext, notificationTypeUid, Notification.ReminderEmailUidStatusReport, "", Notifications.GetReminderHeaderName(platformContext, notificationTypeUid, Notification.ReminderOriginType.SelfReminder), "StatusReportSelfReminderItem")
	{
		base.Item.AddStringItemValue("ResourceUID", NotificationData.DBValueToString(reminderDataRow["ResourceUID"]));
		base.Item.AddStringItemValue("SR_UID", NotificationData.DBValueToString(reminderDataRow["SR_UID"]));
		base.Item.AddStringItemValue("SR_NAME", NotificationData.DBValueToString(reminderDataRow["SR_NAME"]));
		base.Item.AddDateItemValue("SR_RESP_PERIOD_START_DATE", NotificationData.DBValueToDateTime(reminderDataRow["SR_RESP_PERIOD_START_DATE"]), DateFormatType.LongDate);
		base.Item.AddDateItemValue("SR_RESP_PERIOD_FINISH_DATE", NotificationData.DBValueToDateTime(reminderDataRow["SR_RESP_PERIOD_FINISH_DATE"]), DateFormatType.LongDate);
	}
}

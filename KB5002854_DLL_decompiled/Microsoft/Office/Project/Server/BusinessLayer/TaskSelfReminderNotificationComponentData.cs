using System;
using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TaskSelfReminderNotificationComponentData : NotificationComponent
{
	public TaskSelfReminderNotificationComponentData(Guid recipientResourceUid, IPlatformContext platformContext, NotificationTestData notificationTestData, Guid notificationTypeUid, DataRow reminderDataRow)
		: base(notificationTestData, recipientResourceUid, platformContext, notificationTypeUid, Notification.ReminderEmailUidTask, "", Notifications.GetReminderHeaderName(platformContext, notificationTypeUid, Notification.ReminderOriginType.SelfReminder), "TaskSelfReminderItem")
	{
		double num = NotificationData.DBValueToDouble(reminderDataRow["AssignmentWork"]) / 60000.0;
		double num2 = NotificationData.DBValueToDouble(reminderDataRow["AssignmentRemainingWork"]) / 60000.0;
		int attributeValue = ((num != 0.0) ? ((int)Math.Round((num - num2) * 100.0 / num)) : 0);
		base.Item.AddStringItemValue("ResourceUID", NotificationData.DBValueToString(reminderDataRow["ResourceUID"]));
		base.Item.AddStringItemValue("ProjectUid", NotificationData.DBValueToString(reminderDataRow["ProjectUid"]));
		base.Item.AddStringItemValue("ProjectName", NotificationData.DBValueToString(reminderDataRow["ProjectName"]));
		base.Item.AddStringItemValue("TaskName", NotificationData.DBValueToString(reminderDataRow["TaskName"]));
		base.Item.AddStringItemValue("AssignmentUid", NotificationData.DBValueToString(reminderDataRow["AssignmentUid"]));
		base.Item.AddDateItemValue("AssignmentStart", NotificationData.DBValueToDateTime(reminderDataRow["AssignmentStart"]), DateFormatType.LongDate);
		base.Item.AddDateItemValue("AssignmentFinish", NotificationData.DBValueToDateTime(reminderDataRow["AssignmentFinish"]), DateFormatType.LongDate);
		base.Item.AddDecimalItemValue("AssignmentWork", (decimal)num, DecimalDigits.OneDecimalDigit);
		base.Item.AddDecimalItemValue("AssignmentRemainingWork", (decimal)num2, DecimalDigits.OneDecimalDigit);
		base.Item.AddIntItemValue("pctComplete", attributeValue);
	}
}

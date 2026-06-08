using System;
using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TaskManagerReminderNotificationComponentData : NotificationComponent
{
	public TaskManagerReminderNotificationComponentData(Guid recipientResourceUid, IPlatformContext platformContext, NotificationTestData notificationTestData, Guid notificationTypeUid, Notification.ReminderOriginType reminderOrigin, DataRow reminderDataRow)
		: base(notificationTestData, recipientResourceUid, platformContext, notificationTypeUid, Notification.ReminderEmailUidTask, "", Notifications.GetReminderHeaderName(platformContext, notificationTypeUid, reminderOrigin), "TaskManagerReminderItem")
	{
		double num = NotificationData.DBValueToDouble(reminderDataRow["AssignmentWork"]) / 60000.0;
		double num2 = NotificationData.DBValueToDouble(reminderDataRow["AssignmentRemainingWork"]) / 60000.0;
		int attributeValue = ((num != 0.0) ? ((int)Math.Round((num - num2) * 100.0 / num)) : 0);
		base.Item.AddStringItemValue("ManagerUID", NotificationData.DBValueToString(reminderDataRow["ManagerUID"]));
		base.Item.AddStringItemValue("TeamMemberUID", NotificationData.DBValueToString(reminderDataRow["TeamMemberUID"]));
		base.Item.AddStringItemValue("RecipientType", NotificationData.DBValueToString(reminderDataRow["RecipientType"]));
		base.Item.AddStringItemValue("ResourceName", NotificationData.DBValueToString(reminderDataRow["ResourceName"]));
		base.Item.AddStringItemValue("TeamMemberName", NotificationData.DBValueToString(reminderDataRow["TeamMemberName"]));
		base.Item.AddStringItemValue("ProjectUid", NotificationData.DBValueToString(reminderDataRow["ProjectUid"]));
		base.Item.AddStringItemValue("ProjectName", NotificationData.DBValueToString(reminderDataRow["ProjectName"]));
		base.Item.AddStringItemValue("TaskName", NotificationData.DBValueToString(reminderDataRow["TaskName"]));
		base.Item.AddStringItemValue("AssignmentUid", NotificationData.DBValueToString(reminderDataRow["AssignmentUid"]));
		base.Item.AddDateItemValue("AssignmentStart", NotificationData.DBValueToDateTime(reminderDataRow["AssignmentStart"]), DateFormatType.LongDate);
		base.Item.AddDateItemValue("AssignmentFinish", NotificationData.DBValueToDateTime(reminderDataRow["AssignmentFinish"]), DateFormatType.LongDate);
		base.Item.AddDecimalItemValue("AssignmentWork", (decimal)num, DecimalDigits.OneDecimalDigit);
		base.Item.AddDecimalItemValue("AssignmentRemainingWork", (decimal)num2, DecimalDigits.OneDecimalDigit);
		base.Item.AddIntItemValue("pctComplete", attributeValue);
		base.Item.AddStringItemValue("ReminderOriginType", reminderOrigin.ToString());
	}
}

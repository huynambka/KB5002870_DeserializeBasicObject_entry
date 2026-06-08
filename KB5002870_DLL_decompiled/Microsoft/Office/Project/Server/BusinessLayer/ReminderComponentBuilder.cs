using System;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ReminderComponentBuilder
{
	internal static NotificationComponent GetNotificationComponent(Guid recipientResourceUid, IPlatformContext platformContext, NotificationTestData notificationTestData, Guid notificationTypeUid, Notification.ReminderCategory reminderCategory, Notification.ReminderOriginType reminderOrigin, DataRow reminderDataRow)
	{
		if (reminderCategory == Notification.ReminderCategory.StatusReportReminder)
		{
			switch (reminderOrigin)
			{
			case Notification.ReminderOriginType.SelfReminder:
				return new StatusReportSelfReminderNotificationComponentData(recipientResourceUid, platformContext, notificationTestData, notificationTypeUid, reminderDataRow);
			case Notification.ReminderOriginType.ManagerReminder:
			case Notification.ReminderOriginType.ManagerDerivedReminder:
				return new StatusReportManagerReminderNotificationComponentData(recipientResourceUid, platformContext, notificationTestData, notificationTypeUid, reminderOrigin, reminderDataRow);
			}
		}
		if (reminderCategory == Notification.ReminderCategory.TaskReminder)
		{
			switch (reminderOrigin)
			{
			case Notification.ReminderOriginType.SelfReminder:
				return new TaskSelfReminderNotificationComponentData(recipientResourceUid, platformContext, notificationTestData, notificationTypeUid, reminderDataRow);
			case Notification.ReminderOriginType.ManagerReminder:
			case Notification.ReminderOriginType.ManagerDerivedReminder:
				return new TaskManagerReminderNotificationComponentData(recipientResourceUid, platformContext, notificationTestData, notificationTypeUid, reminderOrigin, reminderDataRow);
			}
		}
		if (reminderCategory == Notification.ReminderCategory.TimesheetReminder && reminderOrigin == Notification.ReminderOriginType.SelfReminder)
		{
			return new TimesheetReminderNotificationComponentData(recipientResourceUid, platformContext, notificationTestData, notificationTypeUid, reminderDataRow);
		}
		if (reminderCategory == Notification.ReminderCategory.EngagementReminder && reminderOrigin == Notification.ReminderOriginType.SelfReminder)
		{
			return new EngagementRequestReminderNotificationComponentData(recipientResourceUid, platformContext, notificationTestData, notificationTypeUid, reminderDataRow);
		}
		throw new NotificationException($"GetNotificationComponent invoked for an unknown reminder type. reminderCategory = {reminderCategory}");
	}
}

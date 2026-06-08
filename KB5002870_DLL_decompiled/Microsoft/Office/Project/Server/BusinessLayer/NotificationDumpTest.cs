using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class NotificationDumpTest
{
	private IPlatformContext _context;

	public NotificationDumpTest(IPlatformContext context)
	{
		_context = context;
	}

	internal bool VerifyTestMode(NotificationData notificationData)
	{
		if (notificationData.EmailTypeUid == Notification.NotificationEmailUidTestMode)
		{
			string itemValue = notificationData.XmlBuilder.GetItemValue("TestMode");
			if (itemValue == "QT")
			{
				Notifications.TestMode = NotificationTestMode.TestQT;
			}
			else if (itemValue == "Dump")
			{
				string itemValue2 = notificationData.XmlBuilder.GetItemValue("TestModeLcid");
				int emailLanguageId = int.Parse(itemValue2);
				string itemValue3 = notificationData.XmlBuilder.GetItemValue("TestModeEmailMode");
				int emailMode = int.Parse(itemValue3);
				string itemValue4 = notificationData.XmlBuilder.GetItemValue("TestModeEmailUid");
				Guid testModeEmailUid = new Guid(itemValue4);
				NotificationTestData notificationTestData = new NotificationTestData(emailLanguageId, emailMode, isInDumpMode: true, isSettingQTMode: false);
				ApplyDumpTest(notificationTestData, testModeEmailUid);
			}
			else
			{
				Notifications.TestMode = NotificationTestMode.NoTestMode;
			}
			return true;
		}
		return false;
	}

	private void ApplyDumpTest(NotificationTestData notificationTestData, Guid testModeEmailUid)
	{
		Guid guid = PSUtility.NewSequentialUid();
		Guid guid2 = PSUtility.NewSequentialUid();
		List<NotificationData> list = new List<NotificationData>();
		CompositeNotificationBuilder compositeNotificationBuilder = new CompositeNotificationBuilder();
		DumpRegularAlerts(notificationTestData, testModeEmailUid, list, compositeNotificationBuilder, guid, guid2);
		DumpProjectPublishAlerts(notificationTestData, testModeEmailUid, compositeNotificationBuilder, guid, guid2);
		DumpReminders(notificationTestData, testModeEmailUid, compositeNotificationBuilder, guid);
		Notifications notifications = new Notifications(_context);
		foreach (NotificationData item in list)
		{
			notifications.SendNotification(item, applySubscriptionMatching: false);
		}
		notifications.SendNotifications(compositeNotificationBuilder, applySubscriptionMatching: false);
	}

	private void DumpRegularAlerts(NotificationTestData notificationTestData, Guid testModeEmailUid, List<NotificationData> notificationDataList, CompositeNotificationBuilder compositeNotificationBuilder, Guid recipientUid, Guid managerUid)
	{
		DumpStatusReportRequestChangedAlert(notificationTestData, testModeEmailUid, notificationDataList, recipientUid);
		DumpResourceSubmitsStatusReportAlert(notificationTestData, testModeEmailUid, notificationDataList, recipientUid);
		DumpResourceSubmitsNewTaskAlert(notificationTestData, testModeEmailUid, notificationDataList, recipientUid);
		DumpManagerRejectsNewTaskAlert(notificationTestData, testModeEmailUid, notificationDataList, recipientUid);
		DumpManagerRejectsNewAssignmentAlert(notificationTestData, testModeEmailUid, notificationDataList, recipientUid);
		DumpResourceUpdatesAssignmentAlert(notificationTestData, testModeEmailUid, compositeNotificationBuilder, recipientUid);
		DumpManagerRejectsUpdateToAssignmentAlert(notificationTestData, testModeEmailUid, notificationDataList, recipientUid);
		DumpTaskDelegationRequestAlert(notificationTestData, testModeEmailUid, notificationDataList, recipientUid);
		DumpManagerRequestsTaskUpdateAlert(notificationTestData, testModeEmailUid, notificationDataList, recipientUid);
		DumpResourceSubmitsAdminTimeAlert(notificationTestData, testModeEmailUid, notificationDataList, recipientUid, managerUid);
		DumpQueueJobFailedAlert(notificationTestData, testModeEmailUid, notificationDataList, recipientUid);
		DumpEnterpriseResourceDeletedAlert(notificationTestData, testModeEmailUid, compositeNotificationBuilder, recipientUid);
	}

	private void DumpStatusReportRequestChangedAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, List<NotificationData> notificationDataList, Guid recipientUid)
	{
		if (!(testModeEmailUid == Notification.AlertEmailUidStatusReportRequestChanged) && !(testModeEmailUid == Guid.Empty))
		{
			return;
		}
		List<NotificationData> listOfNotifications = StatusReportRequestChangedNotificationData.GetListOfNotifications(_context, notificationTestData, recipientUid, PlatformContextUtility.GetCurrentDateTime(_context), "ManagerName", "ReportName");
		foreach (NotificationData item in listOfNotifications)
		{
			notificationDataList.Add(item);
		}
	}

	private void DumpResourceSubmitsStatusReportAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, List<NotificationData> notificationDataList, Guid recipientUid)
	{
		if (testModeEmailUid == Notification.AlertEmailUidResourceSubmitsStatusReport || testModeEmailUid == Guid.Empty)
		{
			notificationDataList.Add(new ResourceSubmitsStatusReportNotificationData(_context, notificationTestData, "ResourceName", "ManagerName", "StatusReportName", PlatformContextUtility.GetCurrentDateTime(_context), recipientUid, ResourceSubmitsStatusReportNotificationData.SubmitMode.New));
		}
	}

	private void DumpResourceSubmitsNewTaskAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, List<NotificationData> notificationDataList, Guid recipientUid)
	{
		if (testModeEmailUid == Notification.AlertEmailUidResourceSubmitsNewTask || testModeEmailUid == Guid.Empty)
		{
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
			notificationDataList.Add(new ResourceSubmitsNewTaskNotificationData(_context, notificationTestData, PSUtility.NewSequentialUid(), PSUtility.NewSequentialUid(), "ProjectName", PSUtility.NewSequentialUid(), "TaskName", PSUtility.NewSequentialUid(), "ResourceName", recipientUid, "ProjectName", currentDateTime, currentDateTime.AddDays(1.0), 8.0, 8.0));
		}
	}

	private void DumpManagerRejectsNewTaskAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, List<NotificationData> notificationDataList, Guid recipientUid)
	{
		if (testModeEmailUid == Notification.AlertEmailUidManagerRejectsNewTask || testModeEmailUid == Guid.Empty)
		{
			ManagerRejectsNewTaskNotificationData managerRejectsNewTaskNotificationData = new ManagerRejectsNewTaskNotificationData(_context, notificationTestData, PSUtility.NewSequentialUid(), "ProjectName", recipientUid, "ResourceName", PSUtility.NewSequentialUid(), "ManagerName", "Comment");
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
			for (int i = 0; i < 5; i++)
			{
				managerRejectsNewTaskNotificationData.AddTask(PSUtility.NewSequentialUid(), PSUtility.NewSequentialUid(), "TaskName" + i, currentDateTime, currentDateTime.AddDays(1.0), 8.0, 8.0);
			}
			notificationDataList.Add(managerRejectsNewTaskNotificationData);
		}
	}

	private void DumpManagerRejectsNewAssignmentAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, List<NotificationData> notificationDataList, Guid recipientUid)
	{
		if (testModeEmailUid == Notification.AlertEmailUidManagerRejectsNewAssignment || testModeEmailUid == Guid.Empty)
		{
			ManagerRejectsNewAssignmentNotificationData managerRejectsNewAssignmentNotificationData = new ManagerRejectsNewAssignmentNotificationData(_context, notificationTestData, PSUtility.NewSequentialUid(), "ProjectName", recipientUid, "ResourceName", PSUtility.NewSequentialUid(), "ManagerName", "Comment");
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
			for (int i = 0; i < 5; i++)
			{
				managerRejectsNewAssignmentNotificationData.AddAssignment(PSUtility.NewSequentialUid(), PSUtility.NewSequentialUid(), "TaskName" + i, currentDateTime, currentDateTime.AddDays(1.0), 8.0, 8.0);
			}
			notificationDataList.Add(managerRejectsNewAssignmentNotificationData);
		}
	}

	private void DumpResourceUpdatesAssignmentAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid recipientUid)
	{
		if (testModeEmailUid == Notification.AlertEmailUidResourceUpdatesAssignment || testModeEmailUid == Guid.Empty)
		{
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
			for (int i = 0; i < 10; i++)
			{
				NotificationComponent notificationComponent = new ResourceUpdatesAssignmentNotificationComponentData(_context, notificationTestData, PSUtility.NewSequentialUid(), PSUtility.NewSequentialUid(), "ProjectName" + i, PSUtility.NewSequentialUid(), "TaskName" + i, PSUtility.NewSequentialUid(), "ResourceName" + i, recipientUid, "ManagerName", currentDateTime, currentDateTime.AddDays(1.0), 8.0, 8.0, "Comment");
				compositeNotificationBuilder.AddNotificationComponent(_context, notificationComponent);
			}
		}
	}

	private void DumpEnterpriseResourceDeletedAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid recipientUid)
	{
		if (testModeEmailUid == Notification.AlertEmailUidEnterpriseResourceToLocalResource || testModeEmailUid == Guid.Empty)
		{
			for (int i = 0; i < 10; i++)
			{
				NotificationComponent notificationComponent = new EnterpriseResourceToLocalResourceNotificationComponentData(_context, notificationTestData, recipientUid, PSUtility.NewSequentialUid(), PSUtility.NewSequentialUid(), "projectOwnerName", "projectName" + i, "resourceName" + i, "comment");
				compositeNotificationBuilder.AddNotificationComponent(_context, notificationComponent);
			}
		}
	}

	private void DumpManagerRejectsUpdateToAssignmentAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, List<NotificationData> notificationDataList, Guid recipientUid)
	{
		if (testModeEmailUid == Notification.AlertEmailUidManagerRejectsUpdateToAssignment || testModeEmailUid == Guid.Empty)
		{
			ManagerRejectsUpdateToAssignmentNotificationData managerRejectsUpdateToAssignmentNotificationData = new ManagerRejectsUpdateToAssignmentNotificationData(_context, notificationTestData, PSUtility.NewSequentialUid(), "ProjectName", recipientUid, "ResourceName", PSUtility.NewSequentialUid(), "ManagerName", "Comment");
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
			for (int i = 0; i < 5; i++)
			{
				managerRejectsUpdateToAssignmentNotificationData.AddAssignment(PSUtility.NewSequentialUid(), PSUtility.NewSequentialUid(), "TaskName" + i, currentDateTime, currentDateTime.AddDays(1.0), 8.0, 8.0);
			}
			notificationDataList.Add(managerRejectsUpdateToAssignmentNotificationData);
		}
	}

	private void DumpTaskDelegationRequestAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, List<NotificationData> notificationDataList, Guid recipientUid)
	{
		if (testModeEmailUid == Notification.AlertEmailUidTaskDelegationRequest || testModeEmailUid == Guid.Empty)
		{
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
			TaskDelegationRequestNotificationData taskDelegationRequestNotificationData = new TaskDelegationRequestNotificationData(_context, notificationTestData, PSUtility.NewSequentialUid(), "ProjectName", PSUtility.NewSequentialUid(), "DelegatorResourceName", recipientUid, "ManagerName", "TaskName", PSUtility.NewSequentialUid(), currentDateTime, currentDateTime.AddDays(1.0), 8.0, 8.0);
			for (int i = 0; i < 5; i++)
			{
				taskDelegationRequestNotificationData.AddDelegatee(PSUtility.NewSequentialUid(), "DelegateeName" + i);
			}
			notificationDataList.Add(taskDelegationRequestNotificationData);
		}
	}

	private void DumpManagerRequestsTaskUpdateAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, List<NotificationData> notificationDataList, Guid recipientUid)
	{
		if (testModeEmailUid == Notification.AlertEmailUidManagerRequestsTaskUpdate || testModeEmailUid == Guid.Empty)
		{
			ManagerRequestsTaskUpdateNotificationData managerRequestsTaskUpdateNotificationData = new ManagerRequestsTaskUpdateNotificationData(_context, notificationTestData, PSUtility.NewSequentialUid(), "ProjectManagerName", recipientUid, "ResourceName", "Comments");
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
			for (int i = 0; i < 5; i++)
			{
				managerRequestsTaskUpdateNotificationData.AddTask(PSUtility.NewSequentialUid(), "ProjectName" + i, PSUtility.NewSequentialUid(), "TaskName" + i, currentDateTime, currentDateTime.AddDays(1.0), 8.0, 8.0);
			}
			notificationDataList.Add(managerRequestsTaskUpdateNotificationData);
		}
	}

	private void DumpResourceSubmitsAdminTimeAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, List<NotificationData> notificationDataList, Guid recipientUid, Guid managerUid)
	{
		if (!(testModeEmailUid == Notification.AlertEmailUidResourceSubmitsAdminTime) && !(testModeEmailUid == Guid.Empty))
		{
			return;
		}
		List<NotificationData> listOfNotifications = ResourceSubmitsAdminTimeNotificationData.GetListOfNotifications(_context, notificationTestData, recipientUid, "ResourceName", managerUid);
		foreach (NotificationData item in listOfNotifications)
		{
			notificationDataList.Add(item);
		}
	}

	private void DumpQueueJobFailedAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, List<NotificationData> notificationDataList, Guid recipientUid)
	{
		if (testModeEmailUid == Notification.AlertEmailUidQueueJobFailed || testModeEmailUid == Guid.Empty)
		{
			PSError pSError = new PSError();
			pSError.AddGeneralErrorTag(7685131u, ULSCat.msoulscat_PS_ProjectNotifications, "ErrorName", PSErrorID.GeneralQueueJobFailed, PSUtility.NewSequentialUid(), Environment.MachineName);
			pSError.AddGeneralErrorTag(7685132u, ULSCat.msoulscat_PS_ProjectNotifications, "ErrorName", PSErrorID.ReportingProjectChangeMessageFailed, "Message", "Exception");
			notificationDataList.Add(new QueueJobFailedNotificationData2(_context, notificationTestData, recipientUid, PSUtility.NewSequentialUid(), QueueConstants.QueueMsgType.ReportingProjectPublish, QueueConstants.JobState.Failed, 50, PlatformContextUtility.GetCurrentDateTime(_context), pSError));
		}
	}

	private void DumpProjectPublishAlerts(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid resourceUid, Guid ownerUid)
	{
		if (testModeEmailUid == Notification.AlertEmailUidAssignmentsChanged || testModeEmailUid == Guid.Empty)
		{
			string text = "Owner Name";
			string resourceName = "Resource Name";
			Guid projectUid = PSUtility.NewSequentialUid();
			DumpNewAssignmentAlert(notificationTestData, testModeEmailUid, compositeNotificationBuilder, projectUid, ownerUid, text, ownerUid, text);
			DumpNewAssignmentAlert(notificationTestData, testModeEmailUid, compositeNotificationBuilder, projectUid, resourceUid, resourceName, ownerUid, text);
			DumpAssignmentModifiedAlert(notificationTestData, testModeEmailUid, compositeNotificationBuilder, projectUid, ownerUid, text, ownerUid, text);
			DumpAssignmentModifiedAlert(notificationTestData, testModeEmailUid, compositeNotificationBuilder, projectUid, resourceUid, resourceName, ownerUid, text);
			DumpAssignmentDeletedAlert(notificationTestData, testModeEmailUid, compositeNotificationBuilder, projectUid, ownerUid, text, ownerUid, text);
			DumpAssignmentDeletedAlert(notificationTestData, testModeEmailUid, compositeNotificationBuilder, projectUid, resourceUid, resourceName, ownerUid, text);
		}
	}

	private void DumpNewAssignmentAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid projectUid, Guid resourceUid, string resourceName, Guid ownerUid, string ownerName)
	{
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		for (int i = 0; i < 2; i++)
		{
			if (ownerUid == resourceUid)
			{
				compositeNotificationBuilder.AddNotificationComponent(_context, new NewAssignmentNotificationData(_context, notificationTestData, projectUid, "ProjectName", resourceUid, resourceName, PSUtility.NewSequentialUid(), "TaskName" + i + AssignmentResourceRelationship.ResourceIsAssigned, PSUtility.NewSequentialUid(), 8.0, 4.0, currentDateTime, currentDateTime.AddDays(1.0), ownerUid, ownerName, AssignmentResourceRelationship.ResourceIsAssigned));
			}
			else
			{
				compositeNotificationBuilder.AddNotificationComponent(_context, new NewAssignmentNotificationData(_context, notificationTestData, projectUid, "ProjectName", resourceUid, resourceName, PSUtility.NewSequentialUid(), "TaskName" + i + AssignmentResourceRelationship.ResourceIsOwner, PSUtility.NewSequentialUid(), 8.0, 4.0, currentDateTime, currentDateTime.AddDays(1.0), ownerUid, ownerName, AssignmentResourceRelationship.ResourceIsOwner));
			}
		}
	}

	private void DumpAssignmentModifiedAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid projectUid, Guid resourceUid, string resourceName, Guid ownerUid, string ownerName)
	{
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		for (int i = 0; i < 2; i++)
		{
			if (ownerUid == resourceUid)
			{
				compositeNotificationBuilder.AddNotificationComponent(_context, new AssignmentModifiedNotificationData(_context, notificationTestData, projectUid, "ProjectName", resourceUid, resourceName, PSUtility.NewSequentialUid(), "TaskName" + i + AssignmentResourceRelationship.ResourceIsAssigned, PSUtility.NewSequentialUid(), 8.0, 4.0, currentDateTime, currentDateTime.AddDays(1.0), ownerUid, ownerName, AssignmentResourceRelationship.ResourceIsAssigned));
			}
			else
			{
				compositeNotificationBuilder.AddNotificationComponent(_context, new AssignmentModifiedNotificationData(_context, notificationTestData, projectUid, "ProjectName", resourceUid, resourceName, PSUtility.NewSequentialUid(), "TaskName" + i + AssignmentResourceRelationship.ResourceIsOwner, PSUtility.NewSequentialUid(), 8.0, 4.0, currentDateTime, currentDateTime.AddDays(1.0), ownerUid, ownerName, AssignmentResourceRelationship.ResourceIsOwner));
			}
		}
	}

	private void DumpAssignmentDeletedAlert(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid projectUid, Guid resourceUid, string resourceName, Guid ownerUid, string ownerName)
	{
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		for (int i = 0; i < 2; i++)
		{
			if (ownerUid == resourceUid)
			{
				compositeNotificationBuilder.AddNotificationComponent(_context, new AssignmentDeletedNotificationData(_context, notificationTestData, projectUid, "ProjectName", resourceUid, resourceName, PSUtility.NewSequentialUid(), "TaskName" + i + AssignmentResourceRelationship.ResourceIsAssigned, PSUtility.NewSequentialUid(), 8.0, 4.0, currentDateTime, currentDateTime.AddDays(1.0), ownerUid, ownerName, AssignmentResourceRelationship.ResourceIsAssigned));
			}
			else
			{
				compositeNotificationBuilder.AddNotificationComponent(_context, new AssignmentDeletedNotificationData(_context, notificationTestData, projectUid, "ProjectName", resourceUid, resourceName, PSUtility.NewSequentialUid(), "TaskName" + i + AssignmentResourceRelationship.ResourceIsOwner, PSUtility.NewSequentialUid(), 8.0, 4.0, currentDateTime, currentDateTime.AddDays(1.0), ownerUid, ownerName, AssignmentResourceRelationship.ResourceIsOwner));
			}
		}
	}

	private void DumpReminders(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid resourceUid)
	{
		if (testModeEmailUid == Notification.ReminderEmailUidTask || testModeEmailUid == Guid.Empty)
		{
			DumpSelfTaskReminder(notificationTestData, testModeEmailUid, compositeNotificationBuilder, resourceUid);
			DumpManagerTaskReminder(notificationTestData, testModeEmailUid, compositeNotificationBuilder, resourceUid);
			DumpManagerDerivedTaskReminder(notificationTestData, testModeEmailUid, compositeNotificationBuilder, resourceUid);
		}
		if (testModeEmailUid == Notification.ReminderEmailUidStatusReport || testModeEmailUid == Guid.Empty)
		{
			DumpSelfStatusReportReminder(notificationTestData, testModeEmailUid, compositeNotificationBuilder, resourceUid);
			DumpManagerStatusReportReminder(notificationTestData, testModeEmailUid, compositeNotificationBuilder, resourceUid);
			DumpManagerDerivedStatusReportReminder(notificationTestData, testModeEmailUid, compositeNotificationBuilder, resourceUid);
		}
		if (testModeEmailUid == Notification.ReminderEmailUidTimesheet || testModeEmailUid == Guid.Empty)
		{
			DumpSelfTimesheetReminder(notificationTestData, testModeEmailUid, compositeNotificationBuilder, resourceUid);
		}
		if (testModeEmailUid == Notification.ReminderEmailUidEngagementRequest || testModeEmailUid == Guid.Empty)
		{
			DumpManagerEngagementRequestReminder(notificationTestData, testModeEmailUid, compositeNotificationBuilder, resourceUid);
		}
	}

	private void DumpSelfTaskReminder(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid resourceUid)
	{
		DataTable dataTable = SetupSelfTaskDataTable();
		Guid reminderUid = Guid.Empty;
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		DateTime dateTime = currentDateTime;
		DateTime dateTime2 = currentDateTime.AddDays(1.0);
		while (GetNextSelfTaskReminder(ref reminderUid))
		{
			for (int i = 0; i < 2; i++)
			{
				Guid guid = PSUtility.NewSequentialUid();
				string value = "Project" + i;
				for (int j = 0; j < 3; j++)
				{
					Guid guid2 = PSUtility.NewSequentialUid();
					string value2 = "Task" + j;
					DataRow dataRow = dataTable.NewRow();
					dataRow["ResourceUID"] = resourceUid;
					dataRow["ReminderTypeUID"] = reminderUid;
					dataRow["ProjectUid"] = guid;
					dataRow["ProjectName"] = value;
					dataRow["TaskName"] = value2;
					dataRow["AssignmentUid"] = guid2;
					dataRow["AssignmentStart"] = dateTime;
					dataRow["AssignmentFinish"] = dateTime2;
					dataRow["AssignmentWork"] = 8;
					dataRow["AssignmentRemainingWork"] = 8;
					NotificationComponent notificationComponent = ReminderComponentBuilder.GetNotificationComponent(resourceUid, _context, notificationTestData, reminderUid, Notification.ReminderCategory.TaskReminder, Notification.ReminderOriginType.SelfReminder, dataRow);
					compositeNotificationBuilder.AddNotificationComponent(_context, notificationComponent);
				}
			}
		}
	}

	private void DumpManagerTaskReminder(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid resourceUid)
	{
		DataTable dataTable = SetupMgrTaskDataTable();
		Guid reminderUid = Guid.Empty;
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		DateTime dateTime = currentDateTime;
		DateTime dateTime2 = currentDateTime.AddDays(1.0);
		while (GetNextMgrTaskReminder(ref reminderUid))
		{
			for (int i = 0; i < 2; i++)
			{
				Guid guid = PSUtility.NewSequentialUid();
				string value = "Project" + i;
				for (int j = 0; j < 3; j++)
				{
					Guid guid2 = PSUtility.NewSequentialUid();
					Guid guid3 = PSUtility.NewSequentialUid();
					string value2 = "Task" + j;
					DataRow dataRow = dataTable.NewRow();
					dataRow["ManagerUID"] = resourceUid;
					dataRow["TeamMemberUID"] = guid2;
					dataRow["RecipientType"] = 2;
					dataRow["ResourceName"] = "ManagerName";
					dataRow["TeamMemberName"] = "TeamMemberName";
					dataRow["ReminderTypeUID"] = reminderUid;
					dataRow["ProjectUid"] = guid;
					dataRow["ProjectName"] = value;
					dataRow["TaskName"] = value2;
					dataRow["AssignmentUid"] = guid3;
					dataRow["AssignmentStart"] = dateTime;
					dataRow["AssignmentFinish"] = dateTime2;
					dataRow["AssignmentWork"] = 8;
					dataRow["AssignmentRemainingWork"] = 8;
					NotificationComponent notificationComponent = ReminderComponentBuilder.GetNotificationComponent(resourceUid, _context, notificationTestData, reminderUid, Notification.ReminderCategory.TaskReminder, Notification.ReminderOriginType.ManagerReminder, dataRow);
					compositeNotificationBuilder.AddNotificationComponent(_context, notificationComponent);
				}
			}
		}
	}

	private void DumpManagerDerivedTaskReminder(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid resourceUid)
	{
		DataTable dataTable = SetupMgrTaskDataTable();
		Guid reminderUid = Guid.Empty;
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		DateTime dateTime = currentDateTime;
		DateTime dateTime2 = currentDateTime.AddDays(1.0);
		while (GetNextMgrTaskReminder(ref reminderUid))
		{
			for (int i = 0; i < 2; i++)
			{
				Guid guid = PSUtility.NewSequentialUid();
				string value = "Project" + i;
				for (int j = 0; j < 3; j++)
				{
					Guid guid2 = PSUtility.NewSequentialUid();
					Guid guid3 = PSUtility.NewSequentialUid();
					string value2 = "Task" + j;
					DataRow dataRow = dataTable.NewRow();
					dataRow["ManagerUID"] = guid2;
					dataRow["TeamMemberUID"] = resourceUid;
					dataRow["RecipientType"] = 2;
					dataRow["ResourceName"] = "ManagerName";
					dataRow["TeamMemberName"] = "TeamMemberName";
					dataRow["ReminderTypeUID"] = reminderUid;
					dataRow["ProjectUid"] = guid;
					dataRow["ProjectName"] = value;
					dataRow["TaskName"] = value2;
					dataRow["AssignmentUid"] = guid3;
					dataRow["AssignmentStart"] = dateTime;
					dataRow["AssignmentFinish"] = dateTime2;
					dataRow["AssignmentWork"] = 8;
					dataRow["AssignmentRemainingWork"] = 8;
					NotificationComponent notificationComponent = ReminderComponentBuilder.GetNotificationComponent(resourceUid, _context, notificationTestData, reminderUid, Notification.ReminderCategory.TaskReminder, Notification.ReminderOriginType.ManagerDerivedReminder, dataRow);
					compositeNotificationBuilder.AddNotificationComponent(_context, notificationComponent);
				}
			}
		}
	}

	private void DumpSelfStatusReportReminder(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid resourceUid)
	{
		DataTable dataTable = Notifications.SetupSelfSRDataTable();
		Guid reminderUid = Guid.Empty;
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		DateTime dateTime = currentDateTime;
		DateTime dateTime2 = currentDateTime.AddDays(1.0);
		while (GetNextSelfStatusReportReminder(ref reminderUid))
		{
			for (int i = 0; i < 2; i++)
			{
				DataRow dataRow = dataTable.NewRow();
				Guid guid = PSUtility.NewSequentialUid();
				dataRow["ResourceUID"] = resourceUid;
				dataRow["REMINDER_UID"] = reminderUid;
				dataRow["SR_UID"] = guid;
				dataRow["SR_NAME"] = "StatusReportName" + i;
				dataRow["SR_RESP_PERIOD_START_DATE"] = dateTime;
				dataRow["SR_RESP_PERIOD_FINISH_DATE"] = dateTime2;
				NotificationComponent notificationComponent = ReminderComponentBuilder.GetNotificationComponent(resourceUid, _context, notificationTestData, reminderUid, Notification.ReminderCategory.StatusReportReminder, Notification.ReminderOriginType.SelfReminder, dataRow);
				compositeNotificationBuilder.AddNotificationComponent(_context, notificationComponent);
			}
		}
	}

	private void DumpManagerStatusReportReminder(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid resourceUid)
	{
		DataTable dataTable = Notifications.SetupMgrSRDataTable();
		Guid reminderUid = Guid.Empty;
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		DateTime dateTime = currentDateTime;
		DateTime dateTime2 = currentDateTime.AddDays(1.0);
		while (GetNextMgrStatusReportReminder(ref reminderUid))
		{
			for (int i = 0; i < 2; i++)
			{
				DataRow dataRow = dataTable.NewRow();
				Guid guid = PSUtility.NewSequentialUid();
				Guid guid2 = PSUtility.NewSequentialUid();
				dataRow["ManagerUID"] = resourceUid;
				dataRow["TeamMemberUID"] = guid;
				dataRow["RES_NAME"] = "ManagerName";
				dataRow["TeamMemberName"] = "TeamMemberName";
				dataRow["RECIPIENT_TYPE"] = 2;
				dataRow["REMINDER_UID"] = reminderUid;
				dataRow["SR_UID"] = guid2;
				dataRow["SR_NAME"] = "StatusReportName" + i;
				dataRow["SR_RESP_PERIOD_START_DATE"] = dateTime;
				dataRow["SR_RESP_PERIOD_FINISH_DATE"] = dateTime2;
				NotificationComponent notificationComponent = ReminderComponentBuilder.GetNotificationComponent(resourceUid, _context, notificationTestData, reminderUid, Notification.ReminderCategory.StatusReportReminder, Notification.ReminderOriginType.ManagerReminder, dataRow);
				compositeNotificationBuilder.AddNotificationComponent(_context, notificationComponent);
			}
		}
	}

	private void DumpManagerDerivedStatusReportReminder(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid resourceUid)
	{
		DataTable dataTable = Notifications.SetupMgrSRDataTable();
		Guid reminderUid = Guid.Empty;
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		DateTime dateTime = currentDateTime;
		DateTime dateTime2 = currentDateTime.AddDays(1.0);
		while (GetNextMgrStatusReportReminder(ref reminderUid))
		{
			for (int i = 0; i < 2; i++)
			{
				DataRow dataRow = dataTable.NewRow();
				Guid guid = PSUtility.NewSequentialUid();
				Guid guid2 = PSUtility.NewSequentialUid();
				dataRow["ManagerUID"] = guid;
				dataRow["TeamMemberUID"] = resourceUid;
				dataRow["RES_NAME"] = "ManagerName";
				dataRow["TeamMemberName"] = "TeamMemberName";
				dataRow["RECIPIENT_TYPE"] = 2;
				dataRow["REMINDER_UID"] = reminderUid;
				dataRow["SR_UID"] = guid2;
				dataRow["SR_NAME"] = "StatusReportName" + i;
				dataRow["SR_RESP_PERIOD_START_DATE"] = dateTime;
				dataRow["SR_RESP_PERIOD_FINISH_DATE"] = dateTime2;
				NotificationComponent notificationComponent = ReminderComponentBuilder.GetNotificationComponent(resourceUid, _context, notificationTestData, reminderUid, Notification.ReminderCategory.StatusReportReminder, Notification.ReminderOriginType.ManagerDerivedReminder, dataRow);
				compositeNotificationBuilder.AddNotificationComponent(_context, notificationComponent);
			}
		}
	}

	private void DumpSelfTimesheetReminder(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid resourceUid)
	{
		DataTable dataTable = SetupTimesheetDataTable();
		Guid reminderUid = Guid.Empty;
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		DateTime dateTime = currentDateTime;
		DateTime dateTime2 = currentDateTime.AddDays(1.0);
		while (GetNextTimesheetReminder(ref reminderUid))
		{
			Guid guid = PSUtility.NewSequentialUid();
			DataRow dataRow = dataTable.NewRow();
			for (int i = 0; i < 2; i++)
			{
				dataRow["ResourceUID"] = resourceUid;
				dataRow["ReminderTypeUID"] = reminderUid;
				dataRow["PeriodUID"] = guid;
				dataRow["PeriodStart"] = dateTime;
				dataRow["PeriodFinish"] = dateTime2;
				dataRow["ResourceName"] = "ResourceName";
				NotificationComponent notificationComponent = ReminderComponentBuilder.GetNotificationComponent(resourceUid, _context, notificationTestData, reminderUid, Notification.ReminderCategory.TimesheetReminder, Notification.ReminderOriginType.SelfReminder, dataRow);
				compositeNotificationBuilder.AddNotificationComponent(_context, notificationComponent);
			}
		}
	}

	private void DumpManagerEngagementRequestReminder(NotificationTestData notificationTestData, Guid testModeEmailUid, CompositeNotificationBuilder compositeNotificationBuilder, Guid resourceUid)
	{
		DataTable dataTable = SetupMgrEngagementDataTable();
		Guid reminderUidResourceEngagementRequest = Notification.ReminderUidResourceEngagementRequest;
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		DateTime dateTime = currentDateTime;
		DateTime dateTime2 = currentDateTime.AddDays(1.0);
		for (int i = 0; i < 2; i++)
		{
			string text = "Project" + i;
			for (int j = 0; j < 3; j++)
			{
				string text2 = "Resource" + j;
				string value = $"{text}-{text2}";
				DataRow dataRow = dataTable.NewRow();
				dataRow["ResourceUID"] = resourceUid;
				dataRow["ReminderTypeUID"] = reminderUidResourceEngagementRequest;
				dataRow["TeamMemberName"] = text2;
				dataRow["ProjectName"] = text;
				dataRow["EngagementStart"] = dateTime;
				dataRow["EngagementFinish"] = dateTime2;
				dataRow["EngagementName"] = value;
				NotificationComponent notificationComponent = ReminderComponentBuilder.GetNotificationComponent(resourceUid, _context, notificationTestData, reminderUidResourceEngagementRequest, Notification.ReminderCategory.EngagementReminder, Notification.ReminderOriginType.SelfReminder, dataRow);
				compositeNotificationBuilder.AddNotificationComponent(_context, notificationComponent);
			}
		}
	}

	private static bool GetNextSelfTaskReminder(ref Guid reminderUid)
	{
		if (reminderUid == Guid.Empty)
		{
			reminderUid = Notification.ReminderUidBeforeMyTasksStart;
			return true;
		}
		if (reminderUid == Notification.ReminderUidBeforeMyTasksStart)
		{
			reminderUid = Notification.ReminderUidBeforeMyTasksAreDue;
			return true;
		}
		if (reminderUid == Notification.ReminderUidBeforeMyTasksAreDue)
		{
			reminderUid = Notification.ReminderUidBeforeMyTasksAreDueUntilComplete;
			return true;
		}
		if (reminderUid == Notification.ReminderUidBeforeMyTasksAreDueUntilComplete)
		{
			reminderUid = Notification.ReminderUidMyStartedIncompleteTasks;
			return true;
		}
		if (reminderUid == Notification.ReminderUidMyStartedIncompleteTasks)
		{
			reminderUid = Notification.ReminderUidAfterMyTasksAreOverdue;
			return true;
		}
		if (reminderUid == Notification.ReminderUidAfterMyTasksAreOverdue)
		{
			reminderUid = Notification.ReminderUidAfterMyTasksAreOverdueUntilComplete;
			return true;
		}
		return false;
	}

	private static bool GetNextMgrTaskReminder(ref Guid reminderUid)
	{
		if (reminderUid == Guid.Empty)
		{
			reminderUid = Notification.ReminderUidBeforeTheirTasksAreDue;
			return true;
		}
		if (reminderUid == Notification.ReminderUidBeforeTheirTasksAreDue)
		{
			reminderUid = Notification.ReminderUidAfterTheirTasksAreOverdue;
			return true;
		}
		if (reminderUid == Notification.ReminderUidAfterTheirTasksAreOverdue)
		{
			reminderUid = Notification.ReminderUidAfterTheirTasksStartedButHaveNoWork;
			return true;
		}
		if (reminderUid == Notification.ReminderUidAfterTheirTasksStartedButHaveNoWork)
		{
			reminderUid = Notification.ReminderUidAfterTheirTasksAreOverdueUntilComplete;
			return true;
		}
		return false;
	}

	private static bool GetNextSelfStatusReportReminder(ref Guid reminderUid)
	{
		if (reminderUid == Guid.Empty)
		{
			reminderUid = Notification.ReminderUidBeforeMyStatusReportsAreDue;
			return true;
		}
		if (reminderUid == Notification.ReminderUidBeforeMyStatusReportsAreDue)
		{
			reminderUid = Notification.ReminderUidAfterMyStatusReportsAreOverdue;
			return true;
		}
		if (reminderUid == Notification.ReminderUidAfterMyStatusReportsAreOverdue)
		{
			reminderUid = Notification.ReminderUidAfterMyStatusReportsAreOverdueUntilSubmitted;
			return true;
		}
		if (reminderUid == Notification.ReminderUidAfterMyStatusReportsAreOverdueUntilSubmitted)
		{
			reminderUid = Notification.ReminderUidUntilMyStatusReportsAreSubmitted;
			return true;
		}
		return false;
	}

	private static bool GetNextMgrStatusReportReminder(ref Guid reminderUid)
	{
		if (reminderUid == Guid.Empty)
		{
			reminderUid = Notification.ReminderUidBeforeTheirStatusReportsAreDue;
			return true;
		}
		if (reminderUid == Notification.ReminderUidBeforeTheirStatusReportsAreDue)
		{
			reminderUid = Notification.ReminderUidAfterTheirStatusReportsAreOverdue;
			return true;
		}
		if (reminderUid == Notification.ReminderUidAfterTheirStatusReportsAreOverdue)
		{
			reminderUid = Notification.ReminderUidAfterTheirStatusReportsAreOverdueUntilComplete;
			return true;
		}
		return false;
	}

	private static bool GetNextTimesheetReminder(ref Guid reminderUid)
	{
		if (reminderUid == Guid.Empty)
		{
			reminderUid = Notification.ReminderUidTimesheetNotSubmitted;
			return true;
		}
		return false;
	}

	private static DataTable SetupSelfTaskDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("ResourceUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("ReminderTypeUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("ProjectUid", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("ProjectName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("TaskName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("AssignmentUid", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("AssignmentStart", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("AssignmentFinish", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("AssignmentWork", typeof(decimal)));
		dataTable.Columns.Add(new DataColumn("AssignmentRemainingWork", typeof(decimal)));
		return dataTable;
	}

	private static DataTable SetupMgrTaskDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("ManagerUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("TeamMemberUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("RecipientType", typeof(int)));
		dataTable.Columns.Add(new DataColumn("ResourceName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("TeamMemberName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ReminderTypeUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("ProjectUid", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("ProjectName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("TaskName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("AssignmentUid", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("AssignmentStart", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("AssignmentFinish", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("AssignmentWork", typeof(decimal)));
		dataTable.Columns.Add(new DataColumn("AssignmentRemainingWork", typeof(decimal)));
		return dataTable;
	}

	private static DataTable SetupTimesheetDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("ResourceUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("ReminderTypeUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("PeriodUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("PeriodStart", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("PeriodFinish", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("ResourceName", typeof(string)));
		return dataTable;
	}

	private static DataTable SetupMgrEngagementDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("ResourceUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("ReminderTypeUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("TeamMemberName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ProjectName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("EngagementStart", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("EngagementFinish", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("EngagementName", typeof(string)));
		return dataTable;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ResourceSubmitsStatusReportNotificationData : NotificationData
{
	internal enum SubmitMode
	{
		New,
		Updated
	}

	internal ResourceSubmitsStatusReportNotificationData(IPlatformContext platformContext, NotificationTestData notificationTestData, string resourceName, string managerName, string statusReportName, DateTime dueDate, Guid recipientUid, SubmitMode submitMode)
		: base(notificationTestData, recipientUid, platformContext, Notification.AlertUidResourceSubmitsStatusReport, Notification.AlertEmailUidResourceSubmitsStatusReport)
	{
		base.XmlBuilder.AddStringItemValue("ResourceName", resourceName);
		base.XmlBuilder.AddStringItemValue("ManagerName", managerName);
		base.XmlBuilder.AddStringItemValue("ReportName", statusReportName);
		base.XmlBuilder.AddDateItemValue("DueDate", dueDate, DateFormatType.LongDate);
		base.XmlBuilder.AddStringItemValue("SubmitMode", submitMode.ToString());
	}

	internal override void PrepareSubject(string sSubject)
	{
		string attribute = base.XmlBuilder.GetAttribute("ResourceName", "value");
		sSubject = string.Format(sSubject, attribute);
		base.SubjectLine = sSubject;
	}

	protected ResourceSubmitsStatusReportNotificationData(SerializationInfo info, StreamingContext streamingContext)
		: base(info, streamingContext)
	{
	}

	internal static List<NotificationData> GetListOfNotifications(IPlatformContext platformContext, NotificationTestData notificationTestData, string resourceName, string managerName, string statusReportName, DateTime dueDate, Guid[] recipientUidArray, SubmitMode submitMode)
	{
		List<NotificationData> list = new List<NotificationData>();
		foreach (Guid recipientUid in recipientUidArray)
		{
			list.Add(new ResourceSubmitsStatusReportNotificationData(platformContext, notificationTestData, resourceName, managerName, statusReportName, dueDate, recipientUid, submitMode));
		}
		return list;
	}
}

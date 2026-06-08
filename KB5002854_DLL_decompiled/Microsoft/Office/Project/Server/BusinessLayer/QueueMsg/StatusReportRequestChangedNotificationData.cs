using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class StatusReportRequestChangedNotificationData : NotificationData
{
	internal enum ChangeMode
	{
		Added,
		Modified,
		Deleted
	}

	internal StatusReportRequestChangedNotificationData(IPlatformContext platformContext, NotificationTestData notificationTestData, Guid resourceUid, DateTime dueDate, string managerName, string reportName, ChangeMode changeMode)
		: base(notificationTestData, resourceUid, platformContext, Notification.AlertUidStatusReportRequestChanged, Notification.AlertEmailUidStatusReportRequestChanged)
	{
		base.XmlBuilder.AddStringItemValue("ManagerName", managerName);
		base.XmlBuilder.AddStringItemValue("ReportName", reportName);
		base.XmlBuilder.AddStringItemValue("ChangeMode", changeMode.ToString());
		base.XmlBuilder.AddDateItemValue("DueDate", dueDate, DateFormatType.LongDate);
	}

	protected StatusReportRequestChangedNotificationData(SerializationInfo info, StreamingContext streamingContext)
		: base(info, streamingContext)
	{
	}

	internal static List<NotificationData> GetListOfNotifications(IPlatformContext platformContext, NotificationTestData notificationTestData, Guid resourceUid, DateTime dueDate, string managerName, string reportName)
	{
		List<NotificationData> list = new List<NotificationData>();
		NotificationData item = new StatusReportRequestChangedNotificationData(platformContext, notificationTestData, resourceUid, dueDate, managerName, reportName, ChangeMode.Added);
		NotificationData item2 = new StatusReportRequestChangedNotificationData(platformContext, notificationTestData, resourceUid, dueDate, managerName, reportName, ChangeMode.Modified);
		NotificationData item3 = new StatusReportRequestChangedNotificationData(platformContext, notificationTestData, resourceUid, dueDate, managerName, reportName, ChangeMode.Deleted);
		list.Add(item);
		list.Add(item3);
		list.Add(item2);
		return list;
	}

	internal override void PrepareSubject(string sSubject)
	{
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(GetResourceEmailLcid());
		string attribute = base.XmlBuilder.GetAttribute("ReportName", "value");
		switch ((ChangeMode)Enum.Parse(typeof(ChangeMode), base.XmlBuilder.GetAttribute("ChangeMode", "value")))
		{
		case ChangeMode.Added:
			sSubject = PrjAdminResourceManager.GetString("PSLS_NOTIF_SubjectAlert_SRNewRequest", cultureInfo);
			break;
		case ChangeMode.Modified:
			sSubject = PrjAdminResourceManager.GetString("PSLS_NOTIF_SubjectAlert_SRModifiedRequest", cultureInfo);
			break;
		case ChangeMode.Deleted:
			sSubject = PrjAdminResourceManager.GetString("PSLS_NOTIF_SubjectAlert_SRDeletedRequest", cultureInfo);
			break;
		}
		if (string.IsNullOrEmpty(sSubject))
		{
			ULS.SendTraceTag(913667128u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, string.Format("[NOTIF] Cannot determine the subject line for StatusReportRequestChangedNotification with resource email language id {1}.", cultureInfo.LCID));
		}
		sSubject = string.Format(sSubject, attribute);
		base.SubjectLine = sSubject;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class NotificationsXSLT
{
	private static Dictionary<Guid, string> xsltMap = new Dictionary<Guid, string>
	{
		{
			Notification.AlertEmailUidAssignmentsChanged,
			NotificationAlertAssignmentsChangedXslt.UnlocalizedXslt
		},
		{
			Notification.AlertEmailUidEnterpriseResourceToLocalResource,
			NotificationAlertEnterpriseResourceToLocalResourceXslt.UnlocalizedXslt
		},
		{
			Notification.AlertEmailUidManagerRejectsNewAssignment,
			NotificationAlertManagerRejectsNewAssignmentXslt.UnlocalizedXslt
		},
		{
			Notification.AlertEmailUidManagerRejectsNewTask,
			NotificationAlertManagerRejectsNewTaskXslt.UnlocalizedXslt
		},
		{
			Notification.AlertEmailUidManagerRejectsUpdateToAssignment,
			NotificationAlertManagerRejectsUpdateToAssignmentXslt.UnlocalizedXslt
		},
		{
			Notification.AlertEmailUidManagerRequestsTaskUpdate,
			NotificationAlertManagerRequestsTaskUpdateXslt.UnlocalizedXslt
		},
		{
			Notification.AlertEmailUidQueueJobFailed,
			NotificationAlertQueueJobFailedXslt.UnlocalizedXslt
		},
		{
			Notification.AlertEmailUidResourceSubmitsAdminTime,
			NotificationAlertResourceSubmitsAdminTimeXslt.UnlocalizedXslt
		},
		{
			Notification.AlertEmailUidResourceSubmitsNewTask,
			NotificationAlertResourceSubmitsNewTaskXslt.UnlocalizedXslt
		},
		{
			Notification.AlertEmailUidResourceSubmitsStatusReport,
			NotificationAlertResourceSubmitsStatusReportXslt.UnlocalizedXslt
		},
		{
			Notification.AlertEmailUidResourceUpdatesAssignment,
			NotificationAlertResourceUpdatesAssignmentXslt.UnlocalizedXslt
		},
		{
			Notification.AlertEmailUidStatusReportRequestChanged,
			NotificationAlertStatusReportRequestChangedXslt.UnlocalizedXslt
		},
		{
			Notification.AlertEmailUidTaskDelegationRequest,
			NotificationAlertTaskDelegationRequestXslt.UnlocalizedXslt
		},
		{
			Notification.ReminderEmailUidEngagementRequest,
			NotificationReminderEngagementReminderXslt.UnlocalizedXslt
		},
		{
			Notification.ReminderEmailUidStatusReport,
			NotificationReminderStatusReportXslt.UnlocalizedXslt
		},
		{
			Notification.ReminderEmailUidTask,
			NotificationReminderTaskXslt.UnlocalizedXslt
		},
		{
			Notification.ReminderEmailUidTimesheet,
			NotificationReminderTimesheetXslt.UnlocalizedXslt
		}
	};

	internal static string GetLocalizedBody(Guid emailTypeGuid, int lcid, IPlatformContext context)
	{
		if (!xsltMap.TryGetValue(emailTypeGuid, out var value))
		{
			return null;
		}
		XElement xElement = ParseXml(NotificationMasterXSLTTemplate.MasterXSLTTemplate);
		XElement xElement2 = (from x in xElement.Elements()
			where x.FirstAttribute.Name == "name"
			select x).FirstOrDefault();
		if (xElement2 == null)
		{
			throw new NotificationException("Unable to find the template node on the master template");
		}
		XElement xElement3 = ParseXml(value);
		foreach (XElement item in xElement3.Elements())
		{
			xElement.Add(item);
		}
		CultureInfo languageCulture = CultureInfo.GetCultureInfo(lcid);
		return Regex.Replace(xElement.ToString(SaveOptions.None), "\\$Resource:(?<token>\\w+)\\$", delegate(Match match)
		{
			string value2 = match.Groups["token"].Value;
			return HttpUtility.HtmlEncode(PrjAdminResourceManager.GetString(value2, languageCulture));
		});
	}

	private static XElement ParseXml(string xml)
	{
		try
		{
			return XElement.Parse(xml);
		}
		catch (XmlException inner)
		{
			throw new NotificationException("Failed to parse xml element.", inner);
		}
	}
}

using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.OM;

internal class DeprecationNotifier : INotifier
{
	private const string DeprecationHelpLink = "https://go.microsoft.com/fwlink/?linkid=849673";

	private readonly UserRole role;

	private readonly Guid siteId;

	public DeprecationNotifier(UserRole role, Guid siteId)
	{
		this.role = role;
		this.siteId = siteId;
	}

	public IEnumerable<Notification> GetNotifications(HashSet<MessageSeverity> severities)
	{
		List<Notification> list = new List<Notification>();
		ULS.SendTraceTag(22582020u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DeprecationNotifier.GetNotifications : Begin");
		if (ShouldProcess(severities))
		{
			MessageSeverity messageSeverity = MessageSeverity.Info;
			bool flag;
			if (severities.Contains(MessageSeverity.Error))
			{
				messageSeverity = MessageSeverity.Error;
				flag = true;
			}
			else if (severities.Contains(MessageSeverity.Warn))
			{
				messageSeverity = MessageSeverity.Warn;
				flag = true;
			}
			else
			{
				flag = false;
			}
			if (flag)
			{
				ULS.SendTraceTag(22582022u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DeprecationNotifier.GetNotifications : adding notification with severity '{0}'", messageSeverity);
				if (!new AccessFeature(AccessFeatureId.AccessServicesDeprecationWarningUpdate).IsFeatureFlighted())
				{
					Notification notification = new Notification();
					notification.Message = StringManager.GetString(StringManager.StringId.DeprecationNotification);
					notification.Severity = messageSeverity;
					notification.HelpLink = "https://go.microsoft.com/fwlink/?linkid=849673";
					Notification item = notification;
					list.Add(item);
				}
				else
				{
					Notification notification2 = new Notification();
					notification2.Message = GetNotificationString();
					notification2.Severity = messageSeverity;
					notification2.HelpLink = "https://go.microsoft.com/fwlink/?linkid=849673";
					Notification item2 = notification2;
					list.Add(item2);
				}
			}
		}
		ULS.SendTraceTag(22582023u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DeprecationNotifier.GetNotifications : End");
		return list;
	}

	private bool ShouldProcess(HashSet<MessageSeverity> severities)
	{
		if (!new AccessFeature(AccessFeatureId.AccessServicesDeprecationWarning).IsFeatureFlighted())
		{
			return false;
		}
		return severities.Contains(MessageSeverity.Error) || severities.Contains(MessageSeverity.Warn);
	}

	private string GetNotificationString()
	{
		return StringManager.GetString(StringManager.StringId.DeprecationNotification);
	}
}

using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SendScheduledAlertsAndRemindersTimerJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public string Name => "SendScheduledAlertsAndReminders";

	public string DisplayName => PSResourceManager.PSI.GetString("SENDSCHEDULEDALERTSANDREMINDERS_TIMERJOB_TITLE");

	public string Description => PSResourceManager.PSI.GetString("SENDSCHEDULEDALERTSANDREMINDERS_TIMERJOB_DESCRIPTION");

	public bool IsReadOnlySafe => false;

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	public void Execute(IPlatformContext context)
	{
		ULSEvent.eventULS2073.Send();
		try
		{
			context.SendTraceTag(17068108u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: Executing Timer Job for the pwa site:{0}.", context.Site.Url);
			if (new Admin(context).IsEmailNotificationEnabled())
			{
				Notifications notifications = new Notifications(context);
				notifications.CheckAllReminders();
			}
			else
			{
				context.SendTraceTag(17127328u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: Exiting Timer Job without processing Reminders because Email Notification is turned OFF for the pwa site:{0}.", context.Site.Url);
			}
			context.SendTraceTag(17127329u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: Completed executing Timer Job for the pwa site:{0}.", context.Site.Url);
			ULSEvent.eventULS2074.Send();
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS2075.Send(ex.Message);
			throw;
		}
	}
}

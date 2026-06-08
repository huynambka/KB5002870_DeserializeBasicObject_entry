using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class QueueAutoHealTimerJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public bool IsReadOnlySafe => false;

	public string Description => PSResourceManager.Administration.GetString("timerjob_queueautoheal_description");

	public string DisplayName => PSResourceManager.Administration.GetString("timerjob_queueautoheal_title");

	public string Name => "QueueAutoHealJob";

	public SPSchedule Schedule => SPSchedule.FromString("every 30 minutes between 0 and 59");

	public void Execute(IPlatformContext context)
	{
		ULS.SendTraceTag(6953040u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "Starting QueueAutoHealTimerJob for Site:{0}.", context.SiteId);
		QueueSystem queueSystem = new QueueSystem(context);
		IEnumerable<Guid> enumerable = null;
		try
		{
			enumerable = queueSystem.GetTimedOutServers();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6953041u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Unexpected, "Failed to get timed out servers for site:{0}. Exception:{1}", context.SiteId, ex);
		}
		if (enumerable != null)
		{
			foreach (Guid item in enumerable)
			{
				if (item == Guid.Empty)
				{
					continue;
				}
				bool flag = false;
				try
				{
					Guid[] servicedSiteIds = queueSystem.GetServicedSiteIds(item);
					if (servicedSiteIds.Contains(context.SiteId))
					{
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(6953042u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "Jobs are locked by server:{0} but queue on that server is not servicing the site:{1}, jobs will be unlocked.", item, context.SiteId);
					}
				}
				catch (Exception innerException)
				{
					if (innerException.InnerException != null && innerException is TargetInvocationException)
					{
						innerException = innerException.InnerException;
					}
					ULS.SendTraceTag(6953043u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "Failed to get serviced site ids from server:{0}, will unlock processing jobs from this server for site:{1}. Exception:{2}", item, context.SiteId, innerException);
				}
				if (item != Guid.Empty && !flag)
				{
					ULS.SendTraceTag(6953044u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "Unlocking server:{0}, site:{1}.", item, context.SiteId);
					queueSystem.UnlockServerGroups(item);
					ULS.SendTraceTag(6953045u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "Unlocked server:{0}, site:{1}.", item, context.SiteId);
				}
			}
		}
		int processingServerCount = queueSystem.GetProcessingServerCount();
		ULS.SendTraceTag(6953046u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "Site:{0} has {1} processing servers.", context.SiteId, processingServerCount);
		if (processingServerCount < 10)
		{
			int waitingCorrelationCount = queueSystem.GetWaitingCorrelationCount();
			ULS.SendTraceTag(6953047u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "Site:{0} has {1} processible job(s).", context.SiteId, waitingCorrelationCount);
			if (waitingCorrelationCount > 0)
			{
				QueueUtils.NotifyJobsAvailableToQueueService(context, waitingCorrelationCount);
				ULS.SendTraceTag(6953048u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "Site:{0} has {1} processible job(s), notified queue to process them.", context.SiteId, waitingCorrelationCount);
			}
		}
		else
		{
			ULS.SendTraceTag(6953049u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "Site:{0} has {1} processing servers, skip notifying queue about pending jobs.", context.SiteId, processingServerCount);
		}
	}
}

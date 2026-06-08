using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class QueueInFlightJobsHealthRule : ProjectServiceApplicationHealthRule
{
	public QueueInFlightJobsHealthRule(IProjectServiceApplicationHealthRuleContext context)
		: base(context, ProjectServiceApplicationHealthRuleName.QueueInFlightJobs)
	{
	}

	public override ProjectServiceApplicationHealthResult Check()
	{
		PsiServiceApplication psiServiceApplication = SPFarm.Local.GetObject(_context.PsiServiceApplicationId) as PsiServiceApplication;
		if ((SPPersistedObject)(object)psiServiceApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(6874177u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "QueueRunningJobsHealthRule: failed to get project service application with id {0}", _context.PsiServiceApplicationId);
			return null;
		}
		ProjectInstance firstValidInstance = ProjectInstanceManager.GetFirstValidInstance(psiServiceApplication);
		if (firstValidInstance == null)
		{
			ULS.SendTraceTag(3490124u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "QueueRunningJobsHealthRule: no online site ids found for project service application id {0}", _context.PsiServiceApplicationId);
			return null;
		}
		Guid aSiteId = firstValidInstance.SiteId;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		Type queueSystemBoType = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.QueueSystem");
		ProjectServiceApplicationHealthResultStatus resultStatus = ProjectServiceApplicationHealthResultStatus.Passed;
		string localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_QueueJobStatusOk");
		IEnumerable<QueueInFlightJobData> source = ((IEnumerable<SPServer>)SPFarm.Local.Servers).AsParallel().SelectMany(delegate(SPServer server)
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			ULS.SendTraceTag(3490125u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "QueueRunningJobsHealthRule: querying server {0} for running jobs", ((SPPersistedObject)server).DisplayName);
			ProjectQueueServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)server.ServiceInstances).GetValue<ProjectQueueServiceInstance>();
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null && (int)((SPPersistedObject)value).Status == 0)
			{
				QueueInFlightJobData[] array = null;
				try
				{
					using IDisposable disposable = PsiServiceApplication.GetPlatformContext(aSiteId);
					dynamic val = Activator.CreateInstance(queueSystemBoType, disposable);
					array = (QueueInFlightJobData[])val.GetInFlightJobData(((SPPersistedObject)server).Id);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3490126u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "QueueRunningJobsHealthRule: querying server {0} for running jobs threw exception {1}", ((SPPersistedObject)server).DisplayName, ex);
					resultStatus = ProjectServiceApplicationHealthResultStatus.FailedWarning;
				}
				if (array != null)
				{
					return array;
				}
			}
			else
			{
				ULS.SendTraceTag(4575818u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "QueueRunningJobsHealthRule: ProjectQueueServiceInstance not found or not online on server {0}", ((SPPersistedObject)server).DisplayName);
			}
			return new QueueInFlightJobData[0];
		});
		if (resultStatus != ProjectServiceApplicationHealthResultStatus.Passed)
		{
			localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_QueueJobStatusNotAvailable");
		}
		return new ProjectServiceApplicationHealthResult(base.Name, resultStatus, localizedString, source.OrderBy((QueueInFlightJobData item) => item.ServerName).ToArray());
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class QueueServiceInternalStateRule : ProjectServiceApplicationHealthRule
{
	public QueueServiceInternalStateRule(IProjectServiceApplicationHealthRuleContext context)
		: base(context, ProjectServiceApplicationHealthRuleName.QueueServiceInternalState)
	{
	}

	public override ProjectServiceApplicationHealthResult Check()
	{
		PsiServiceApplication psiServiceApplication = SPFarm.Local.GetObject(_context.PsiServiceApplicationId) as PsiServiceApplication;
		if ((SPPersistedObject)(object)psiServiceApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(6874178u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "QueueJobCountHealthRule: failed to get project service application with id {0}", _context.PsiServiceApplicationId);
			return null;
		}
		ProjectInstance firstValidInstance = ProjectInstanceManager.GetFirstValidInstance(psiServiceApplication);
		if (firstValidInstance == null)
		{
			ULS.SendTraceTag(3490127u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "QueueJobCountHealthRule: no online site ids found for project service application id {0}", _context.PsiServiceApplicationId);
			return null;
		}
		Guid aSiteId = firstValidInstance.SiteId;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		Type queueSystemBoType = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.QueueSystem");
		ProjectServiceApplicationHealthResultStatus resultStatus = ProjectServiceApplicationHealthResultStatus.Passed;
		string localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_QueueJobCountOk");
		IEnumerable<QueueServiceInternalStateData> source = from job in ((IEnumerable<SPServer>)SPFarm.Local.Servers).AsParallel().SelectMany(delegate(SPServer server)
			{
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				QueueServiceInternalStateData[] result = new QueueServiceInternalStateData[0];
				ULS.SendTraceTag(3490128u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "QueueJobCountHealthRule: querying server {0} for job runner data", ((SPPersistedObject)server).DisplayName);
				ProjectQueueServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)server.ServiceInstances).GetValue<ProjectQueueServiceInstance>();
				if ((SPPersistedObject)(object)value != (SPPersistedObject)null && (int)((SPPersistedObject)value).Status == 0)
				{
					try
					{
						using IDisposable disposable = PsiServiceApplication.GetPlatformContext(aSiteId);
						dynamic val = Activator.CreateInstance(queueSystemBoType, disposable);
						result = (QueueServiceInternalStateData[])val.GetServiceInternalStateData(((SPPersistedObject)server).Id);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(3490129u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "QueueJobCountHealthRule: querying server {0} for job runner data threw exception {1}", ((SPPersistedObject)server).DisplayName, ex);
						resultStatus = ProjectServiceApplicationHealthResultStatus.FailedWarning;
					}
				}
				else
				{
					ULS.SendTraceTag(4575819u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "QueueJobCountHealthRule: ProjectQueueServiceInstance not found or not online on server {0}", ((SPPersistedObject)server).DisplayName);
				}
				return result;
			})
			orderby job.ServerName, job.SiteUrl
			select job;
		if (resultStatus != ProjectServiceApplicationHealthResultStatus.Passed)
		{
			localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_QueueJobCountNotAvailable");
		}
		return new ProjectServiceApplicationHealthResult(base.Name, resultStatus, localizedString, source.ToArray());
	}
}

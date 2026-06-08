using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class CalcServiceWorkerStateRule : ProjectServiceApplicationHealthRule
{
	public CalcServiceWorkerStateRule(IProjectServiceApplicationHealthRuleContext context)
		: base(context, ProjectServiceApplicationHealthRuleName.CalcServiceWorkerState)
	{
	}

	public override ProjectServiceApplicationHealthResult Check()
	{
		PsiServiceApplication psiServiceApplication = SPFarm.Local.GetObject(_context.PsiServiceApplicationId) as PsiServiceApplication;
		if ((SPPersistedObject)(object)psiServiceApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(6874176u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "CalcServiceWorkerStateRule: failed to get project service application with id {0}", _context.PsiServiceApplicationId);
			return null;
		}
		ProjectInstance firstValidInstance = ProjectInstanceManager.GetFirstValidInstance(psiServiceApplication);
		if (firstValidInstance == null)
		{
			ULS.SendTraceTag(3490120u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "CalcServiceWorkerStateRule: no online site ids found for project service application id {0}", _context.PsiServiceApplicationId);
			return null;
		}
		Guid aSiteId = firstValidInstance.SiteId;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		Type pcsManagerWebType = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.PcsManagerWeb");
		ProjectServiceApplicationHealthResultStatus resultStatus = ProjectServiceApplicationHealthResultStatus.Passed;
		string localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_CalcServiceWorkerStateOk");
		IEnumerable<PcsWorkerStatusData> source = from job in ((IEnumerable<SPServer>)SPFarm.Local.Servers).AsParallel().SelectMany(delegate(SPServer server)
			{
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				ULS.SendTraceTag(3490121u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceWorkerStateRule: querying server {0} for PCS worker data", ((SPPersistedObject)server).DisplayName);
				ProjectCalcServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)server.ServiceInstances).GetValue<ProjectCalcServiceInstance>();
				PcsWorkerStatusData[] result = new PcsWorkerStatusData[0];
				if ((SPPersistedObject)(object)value != (SPPersistedObject)null && (int)((SPPersistedObject)value).Status == 0)
				{
					try
					{
						using IDisposable disposable = PsiServiceApplication.GetPlatformContext(aSiteId);
						dynamic val = Activator.CreateInstance(pcsManagerWebType, disposable);
						result = ((PcsWorkerStatusData[])val.GetPcsWorkerData(server)).Apply(delegate(PcsWorkerStatusData pcsData)
						{
							//IL_0018: Unknown result type (might be due to invalid IL or missing references)
							//IL_001e: Expected O, but got Unknown
							if (pcsData.SiteId != Guid.Empty)
							{
								try
								{
									SPSite val2 = new SPSite(pcsData.SiteId);
									try
									{
										pcsData.SiteUrl = val2.Url;
									}
									finally
									{
										((IDisposable)val2)?.Dispose();
									}
								}
								catch (FileNotFoundException ex2)
								{
									ULS.SendTraceTag(3490122u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "CalcServiceWorkerStateRule: Cannot get SPSite information for SiteId {0}. Exception was: {1}", pcsData.SiteId, ex2.Message);
								}
							}
						}).ToArray();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(3490123u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "CalcServiceWorkerStateRule: querying server {0} for PCS worker data threw exception {1}", ((SPPersistedObject)server).DisplayName, ex);
						resultStatus = ProjectServiceApplicationHealthResultStatus.FailedWarning;
					}
				}
				else
				{
					ULS.SendTraceTag(4575817u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "CalcServiceWorkerStateRule: ProjectCalcServiceInstance not found or not online on server {0}", ((SPPersistedObject)server).DisplayName);
				}
				return result;
			})
			orderby job.ServerName, job.SiteUrl
			select job;
		if (resultStatus != ProjectServiceApplicationHealthResultStatus.Passed)
		{
			localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_CalcServiceWorkerStateNotAvailable");
		}
		return new ProjectServiceApplicationHealthResult(base.Name, resultStatus, localizedString, source.ToArray());
	}
}

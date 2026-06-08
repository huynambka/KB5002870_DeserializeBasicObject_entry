using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Administration.SiteHealth;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class ProjectQueueMissingTriggersRepairableHealthRule : ProjectSiteRepairableHealthRule
{
	public ProjectQueueMissingTriggersRepairableHealthRule(IProjectSiteHealthRuleContext context)
		: base(context, ProjectSiteHealthRuleName.QueueMissingTriggers)
	{
	}

	public override ProjectSiteHealthResult Check()
	{
		object disposable = null;
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			disposable = PsiServiceApplication.GetPlatformContext(_context.SiteId);
			Type typeViaReflection = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.QueueSystem");
			dynamic val = Activator.CreateInstance(typeViaReflection, disposable);
			int num = (int)val.GetTotalUnprocessedJobsInQueue();
			string localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_QueueUnprocessedGroupCount", num);
			return new ProjectSiteHealthResult(base.Name, (SPSiteHealthStatusType)0, localizedString);
		}
		finally
		{
			PSUtility.SafeDispose(ref disposable);
		}
	}

	public override ProjectSiteRepairableHealthResult Repair()
	{
		object disposable = null;
		try
		{
			Type platformContextFactoryTypeViaReflection = Utils.GetPlatformContextFactoryTypeViaReflection();
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			disposable = Utils.GetPlatformContextAsFarmAdminViaReflection(platformContextFactoryTypeViaReflection, _context.SiteId, (SPUrlZone)0);
			Type typeViaReflection = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.QueueSystem");
			dynamic val = Activator.CreateInstance(typeViaReflection, disposable);
			int num = (int)val.GetTotalUnprocessedJobsInQueue();
			string localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_QueueNotifiedGroupCount", num);
			if (num > 0)
			{
				Type typeViaReflection2 = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.Queue.QueueUtils");
				typeViaReflection2.InvokeMember("NotifyJobsAvailableToQueueService", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[2] { disposable, 1 }, CultureInfo.InvariantCulture);
				return new ProjectSiteRepairableHealthResult(base.Name, (SPHealthRepairStatus)0, localizedString);
			}
			return new ProjectSiteRepairableHealthResult(base.Name, (SPHealthRepairStatus)2, localizedString);
		}
		finally
		{
			PSUtility.SafeDispose(ref disposable);
		}
	}
}

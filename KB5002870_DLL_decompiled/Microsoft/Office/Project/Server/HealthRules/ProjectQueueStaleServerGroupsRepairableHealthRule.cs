using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Administration.SiteHealth;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class ProjectQueueStaleServerGroupsRepairableHealthRule : ProjectSiteRepairableHealthRule
{
	public ProjectQueueStaleServerGroupsRepairableHealthRule(IProjectSiteHealthRuleContext context)
		: base(context, ProjectSiteHealthRuleName.QueueStaleServerGroups)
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
			QueueStatusDataSet queueStatusDataSet = (QueueStatusDataSet)val.GetStaleServerGroups();
			if (queueStatusDataSet.Status.Rows.Count > 0)
			{
				string text = string.Join(",", from row in queueStatusDataSet.Status.Rows.OfType<QueueStatusDataSet.StatusRow>()
					select string.Format(CultureInfo.InvariantCulture, "({0}, {1})", new object[2] { row.ServerId, row.JobGroupGUID }));
				string localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_StaleServerGroups", text);
				return new ProjectSiteHealthResult(base.Name, (SPSiteHealthStatusType)1, localizedString);
			}
			string localizedString2 = PrjAdminResourceManager.GetLocalizedString("Rule_AllQueueGroupsOk");
			return new ProjectSiteHealthResult(base.Name, (SPSiteHealthStatusType)0, localizedString2);
		}
		finally
		{
			PSUtility.SafeDispose(ref disposable);
		}
	}

	public override ProjectSiteRepairableHealthResult Repair()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ProjectSiteHealthResult projectSiteHealthResult = Check();
		if ((int)projectSiteHealthResult.Status == 0)
		{
			string localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_AllQueueGroupsOk");
			return new ProjectSiteRepairableHealthResult(base.Name, (SPHealthRepairStatus)2, localizedString);
		}
		object disposable = null;
		try
		{
			Type platformContextFactoryTypeViaReflection = Utils.GetPlatformContextFactoryTypeViaReflection();
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			disposable = Utils.GetPlatformContextAsFarmAdminViaReflection(platformContextFactoryTypeViaReflection, _context.SiteId, (SPUrlZone)0);
			Type typeViaReflection = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.QueueSystem");
			dynamic val = Activator.CreateInstance(typeViaReflection, disposable);
			val.UnlockStaleServerGroups();
			string localizedString2 = PrjAdminResourceManager.GetLocalizedString("Rule_AllStaleGroupsUnlocked");
			return new ProjectSiteRepairableHealthResult(base.Name, (SPHealthRepairStatus)0, localizedString2);
		}
		finally
		{
			PSUtility.SafeDispose(ref disposable);
		}
	}
}

using System;
using System.Reflection;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Administration.SiteHealth;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class ProjectRDBUserViewsRepairableHealthRule : ProjectSiteRepairableHealthRule
{
	public ProjectRDBUserViewsRepairableHealthRule(IProjectSiteHealthRuleContext context)
		: base(context, ProjectSiteHealthRuleName.ProjectRDBUserViewsRepairableHealthRule)
	{
	}

	public override bool RuleApplies()
	{
		return RDBUtils.IsRDBUserViewsEnabled();
	}

	public override ProjectSiteHealthResult Check()
	{
		object disposable = null;
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			disposable = PsiServiceApplication.GetPlatformContext(_context.SiteId);
			Type typeViaReflection = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.Reporting");
			dynamic val = Activator.CreateInstance(typeViaReflection, disposable);
			string localizedString;
			if ((bool)val.VerifyRDBViews())
			{
				localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_RDBUserViewsSuccess");
				return new ProjectSiteHealthResult(base.Name, (SPSiteHealthStatusType)0, localizedString);
			}
			localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_RDBUserViewsFailure");
			return new ProjectSiteHealthResult(base.Name, (SPSiteHealthStatusType)1, localizedString);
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
			Type typeViaReflection = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.Reporting");
			dynamic val = Activator.CreateInstance(typeViaReflection, disposable);
			string localizedString;
			if ((bool)val.RepairRDBViews())
			{
				localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_RDBUserViewsRepairSuccess");
				return new ProjectSiteRepairableHealthResult(base.Name, (SPHealthRepairStatus)0, localizedString);
			}
			localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_RDBUserViewsRepairFailure");
			return new ProjectSiteRepairableHealthResult(base.Name, (SPHealthRepairStatus)1, localizedString);
		}
		finally
		{
			PSUtility.SafeDispose(ref disposable);
		}
	}
}

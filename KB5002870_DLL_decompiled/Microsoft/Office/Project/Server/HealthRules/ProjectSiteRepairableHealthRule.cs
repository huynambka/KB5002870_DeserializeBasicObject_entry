namespace Microsoft.Office.Project.Server.HealthRules;

internal abstract class ProjectSiteRepairableHealthRule : ProjectSiteHealthRule
{
	protected ProjectSiteRepairableHealthRule(IProjectSiteHealthRuleContext context, ProjectSiteHealthRuleName name)
		: base(context, name)
	{
	}

	public abstract ProjectSiteRepairableHealthResult Repair();
}

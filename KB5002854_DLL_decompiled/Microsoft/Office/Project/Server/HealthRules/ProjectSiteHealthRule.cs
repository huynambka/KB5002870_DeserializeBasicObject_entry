using System;

namespace Microsoft.Office.Project.Server.HealthRules;

internal abstract class ProjectSiteHealthRule
{
	protected readonly IProjectSiteHealthRuleContext _context;

	public ProjectSiteHealthRuleName Name { get; private set; }

	protected ProjectSiteHealthRule(IProjectSiteHealthRuleContext context, ProjectSiteHealthRuleName name)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		_context = context;
		Name = name;
	}

	public abstract ProjectSiteHealthResult Check();

	public virtual bool RuleApplies()
	{
		return true;
	}
}

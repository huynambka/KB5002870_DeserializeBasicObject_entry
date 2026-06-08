using System;

namespace Microsoft.Office.Project.Server.HealthRules;

internal abstract class ProjectServiceApplicationHealthRule
{
	protected readonly IProjectServiceApplicationHealthRuleContext _context;

	public ProjectServiceApplicationHealthRuleName Name { get; private set; }

	protected ProjectServiceApplicationHealthRule(IProjectServiceApplicationHealthRuleContext context, ProjectServiceApplicationHealthRuleName name)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		_context = context;
		Name = name;
	}

	public abstract ProjectServiceApplicationHealthResult Check();
}

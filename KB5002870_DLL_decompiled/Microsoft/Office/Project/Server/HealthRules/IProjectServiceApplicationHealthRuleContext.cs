using System;

namespace Microsoft.Office.Project.Server.HealthRules;

public interface IProjectServiceApplicationHealthRuleContext
{
	Guid PsiServiceApplicationId { get; }
}

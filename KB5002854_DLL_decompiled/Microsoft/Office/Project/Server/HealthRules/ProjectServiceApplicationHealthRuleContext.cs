using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class ProjectServiceApplicationHealthRuleContext : IProjectServiceApplicationHealthRuleContext
{
	private PsiServiceApplication _psiServiceApplication;

	public Guid PsiServiceApplicationId => ((SPPersistedObject)_psiServiceApplication).Id;

	protected ProjectServiceApplicationHealthRuleContext(PsiServiceApplication psiSvcApp)
	{
		_psiServiceApplication = psiSvcApp;
	}

	public static ProjectServiceApplicationHealthRuleContext GetInstance(PsiServiceApplication psiSvcApp)
	{
		return new ProjectServiceApplicationHealthRuleContext(psiSvcApp);
	}
}

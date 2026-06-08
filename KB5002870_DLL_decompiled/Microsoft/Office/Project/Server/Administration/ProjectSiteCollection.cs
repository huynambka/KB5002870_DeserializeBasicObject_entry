using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("8B138056-E253-4cee-A2FF-3E8A4F43580E")]
[Obsolete]
internal sealed class ProjectSiteCollection : SPPersistedChildCollection<ProjectSite>
{
	public ProjectSiteCollection(PsiServiceApplication psi)
		: base((SPPersistedObject)(object)psi)
	{
	}
}

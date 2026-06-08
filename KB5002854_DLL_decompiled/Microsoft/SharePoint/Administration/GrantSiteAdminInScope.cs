using System;

namespace Microsoft.SharePoint.Administration;

internal class GrantSiteAdminInScope : IDisposable
{
	private SPSite m_site;

	private bool prevOpMode;

	public GrantSiteAdminInScope(SPSite site)
	{
		m_site = site;
		prevOpMode = m_site.AdministratorOperationMode;
		m_site.AdministratorOperationMode = true;
	}

	public void Dispose()
	{
		m_site.AdministratorOperationMode = prevOpMode;
	}
}

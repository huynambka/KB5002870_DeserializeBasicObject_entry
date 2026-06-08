using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

[ClientCallableType(IsBeta = true, ServerTypeId = "{87136B0D-6FC3-40F8-9348-1A2D332363C1}", DeleteMethodClientName = "DeleteObject")]
public class ScriptSafeDomain
{
	private readonly string m_domainName;

	protected readonly SPSite m_site;

	public ScriptSafeDomain(string domainName, SPSite site)
	{
		if (string.IsNullOrWhiteSpace(domainName))
		{
			throw new ArgumentException("domain");
		}
		m_domainName = domainName;
		m_site = site;
	}

	[ClientCallable(Name = "DeleteObject")]
	public void Delete()
	{
		if (SPKillSwitch.IsActivated(SPScriptSafeDomainsCollection.SettingScriptSafeDomainKillSwitch, "02/06/2018", "SettingScriptSafeDomainKillSwitch"))
		{
			throw new SPExperimentalFeatureException();
		}
		if (!m_site.RootWeb.CurrentUser.IsSiteAdmin || !m_site.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
		{
			throw new UnauthorizedAccessException();
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
		{
			string domainName = m_domainName;
			m_site.ScriptSafeDomains.Remove(domainName);
		}
	}
}

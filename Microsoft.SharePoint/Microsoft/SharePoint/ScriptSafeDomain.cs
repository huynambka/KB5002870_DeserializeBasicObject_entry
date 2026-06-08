using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x020015CD RID: 5581
	[ClientCallableType(IsBeta = true, ServerTypeId = "{87136B0D-6FC3-40F8-9348-1A2D332363C1}", DeleteMethodClientName = "DeleteObject")]
	public class ScriptSafeDomain
	{
		// Token: 0x0600E3D1 RID: 58321 RVA: 0x00598B2A File Offset: 0x00596D2A
		public ScriptSafeDomain(string domainName, SPSite site)
		{
			if (string.IsNullOrWhiteSpace(domainName))
			{
				throw new ArgumentException("domain");
			}
			this.m_domainName = domainName;
			this.m_site = site;
		}

		// Token: 0x0600E3D2 RID: 58322 RVA: 0x00598B54 File Offset: 0x00596D54
		[ClientCallable(Name = "DeleteObject")]
		public void Delete()
		{
			if (SPKillSwitch.IsActivated(SPScriptSafeDomainsCollection.SettingScriptSafeDomainKillSwitch, "02/06/2018", "SettingScriptSafeDomainKillSwitch"))
			{
				throw new SPExperimentalFeatureException();
			}
			if (!this.m_site.RootWeb.CurrentUser.IsSiteAdmin || !this.m_site.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
			{
				throw new UnauthorizedAccessException();
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				string domainName = this.m_domainName;
				this.m_site.ScriptSafeDomains.Remove(domainName);
			}
		}

		// Token: 0x04008F5A RID: 36698
		private readonly string m_domainName;

		// Token: 0x04008F5B RID: 36699
		protected readonly SPSite m_site;
	}
}

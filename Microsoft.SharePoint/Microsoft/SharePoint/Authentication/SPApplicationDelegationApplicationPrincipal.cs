using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x0200101D RID: 4125
	internal sealed class SPApplicationDelegationApplicationPrincipal
	{
		// Token: 0x0600A6F1 RID: 42737 RVA: 0x0043B287 File Offset: 0x00439487
		internal static SPApplicationDelegationApplicationPrincipal Create(string applicationIdentifier)
		{
			return new SPApplicationDelegationApplicationPrincipal(applicationIdentifier);
		}

		// Token: 0x0600A6F2 RID: 42738 RVA: 0x0043B290 File Offset: 0x00439490
		internal static SPApplicationDelegationApplicationPrincipal CreateFromApplicationPrincipalName(string applicationPrincipalName)
		{
			if (string.IsNullOrEmpty(applicationPrincipalName))
			{
				throw new ArgumentNullException("applicationPrincipalName");
			}
			SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, applicationPrincipalName);
			return new SPApplicationDelegationApplicationPrincipal(spapplicationPrincipalName.ApplicationIdentifier);
		}

		// Token: 0x0600A6F3 RID: 42739 RVA: 0x0043B2C3 File Offset: 0x004394C3
		private SPApplicationDelegationApplicationPrincipal(string applicationIdentifier)
		{
			if (string.IsNullOrEmpty(applicationIdentifier))
			{
				throw new ArgumentNullException("applicationIdentifier");
			}
			this.m_ApplicationIdentifier = applicationIdentifier;
		}

		// Token: 0x0600A6F4 RID: 42740 RVA: 0x0043B2E8 File Offset: 0x004394E8
		internal string ToApplicationPrincipalName(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
			SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(this.m_ApplicationIdentifier, null, text);
			return spapplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationRealm);
		}

		// Token: 0x0600A6F5 RID: 42741 RVA: 0x0043B325 File Offset: 0x00439525
		public override string ToString()
		{
			return this.m_ApplicationIdentifier;
		}

		// Token: 0x04006074 RID: 24692
		private string m_ApplicationIdentifier;
	}
}

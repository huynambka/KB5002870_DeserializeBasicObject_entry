using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x02001024 RID: 4132
	internal sealed class SPApplicationPrincipal
	{
		// Token: 0x0600A713 RID: 42771 RVA: 0x0043B8EC File Offset: 0x00439AEC
		internal SPApplicationPrincipal(string nameIdentifier, string displayName, bool trustedForDelegation, List<string> applicationEndpointAuthorities, List<string> applicationPrincipalNames, List<Uri> redirectAddresses)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			if (applicationEndpointAuthorities == null)
			{
				throw new ArgumentNullException("applicationEndpointAuthorities");
			}
			if (applicationPrincipalNames == null)
			{
				throw new ArgumentNullException("applicationPrincipalNames");
			}
			if (string.IsNullOrEmpty(displayName))
			{
				displayName = nameIdentifier;
			}
			this.m_NameIdentifier = nameIdentifier;
			this.m_DisplayName = displayName;
			this.m_TrustedForDelegation = trustedForDelegation;
			this.m_ApplicationEndpointAuthorities = applicationEndpointAuthorities;
			this.m_ApplicationPrincipalNames = applicationPrincipalNames;
			this.m_RedirectAddresses = redirectAddresses;
		}

		// Token: 0x170032BE RID: 12990
		// (get) Token: 0x0600A714 RID: 42772 RVA: 0x0043B968 File Offset: 0x00439B68
		internal string NameIdentifier
		{
			get
			{
				return this.m_NameIdentifier;
			}
		}

		// Token: 0x170032BF RID: 12991
		// (get) Token: 0x0600A715 RID: 42773 RVA: 0x0043B970 File Offset: 0x00439B70
		internal string DisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
		}

		// Token: 0x170032C0 RID: 12992
		// (get) Token: 0x0600A716 RID: 42774 RVA: 0x0043B978 File Offset: 0x00439B78
		internal bool TrustedForDelegation
		{
			get
			{
				return this.m_TrustedForDelegation;
			}
		}

		// Token: 0x170032C1 RID: 12993
		// (get) Token: 0x0600A717 RID: 42775 RVA: 0x0043B980 File Offset: 0x00439B80
		internal List<string> ApplicationEndpointAuthorities
		{
			get
			{
				return this.m_ApplicationEndpointAuthorities;
			}
		}

		// Token: 0x170032C2 RID: 12994
		// (get) Token: 0x0600A718 RID: 42776 RVA: 0x0043B988 File Offset: 0x00439B88
		internal List<string> ApplicationPrincipalNames
		{
			get
			{
				return this.m_ApplicationPrincipalNames;
			}
		}

		// Token: 0x170032C3 RID: 12995
		// (get) Token: 0x0600A719 RID: 42777 RVA: 0x0043B990 File Offset: 0x00439B90
		internal List<Uri> RedirectAddresses
		{
			get
			{
				return this.m_RedirectAddresses;
			}
		}

		// Token: 0x04006089 RID: 24713
		private string m_NameIdentifier;

		// Token: 0x0400608A RID: 24714
		private string m_DisplayName;

		// Token: 0x0400608B RID: 24715
		private bool m_TrustedForDelegation;

		// Token: 0x0400608C RID: 24716
		private List<string> m_ApplicationEndpointAuthorities;

		// Token: 0x0400608D RID: 24717
		private List<string> m_ApplicationPrincipalNames;

		// Token: 0x0400608E RID: 24718
		private List<Uri> m_RedirectAddresses;
	}
}

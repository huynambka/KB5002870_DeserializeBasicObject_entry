using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x02001026 RID: 4134
	internal sealed class SPApplicationPrincipalCreationParameters
	{
		// Token: 0x0600A71F RID: 42783 RVA: 0x0043BA28 File Offset: 0x00439C28
		internal SPApplicationPrincipalCreationParameters(string applicationIdentifier, string displayName, SPApplicationPrincipalCredential applicationPrincipalCredential)
		{
			if (string.IsNullOrEmpty(applicationIdentifier))
			{
				throw new ArgumentNullException("applicationIdentifier");
			}
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentNullException("displayName");
			}
			if (applicationPrincipalCredential == null)
			{
				throw new ArgumentNullException("applicationPrincipalCredential");
			}
			this.m_ApplicationIdentifier = applicationIdentifier;
			this.m_DisplayName = displayName;
			this.m_ApplicationPrincipalCredential = applicationPrincipalCredential;
		}

		// Token: 0x170032C8 RID: 13000
		// (get) Token: 0x0600A720 RID: 42784 RVA: 0x0043BA84 File Offset: 0x00439C84
		internal string ApplicationIdentifier
		{
			get
			{
				return this.m_ApplicationIdentifier;
			}
		}

		// Token: 0x170032C9 RID: 13001
		// (get) Token: 0x0600A721 RID: 42785 RVA: 0x0043BA8C File Offset: 0x00439C8C
		internal string DisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
		}

		// Token: 0x170032CA RID: 13002
		// (get) Token: 0x0600A722 RID: 42786 RVA: 0x0043BA94 File Offset: 0x00439C94
		internal SPApplicationPrincipalCredential ApplicationPrincipalCredential
		{
			get
			{
				return this.m_ApplicationPrincipalCredential;
			}
		}

		// Token: 0x170032CB RID: 13003
		// (get) Token: 0x0600A723 RID: 42787 RVA: 0x0043BA9C File Offset: 0x00439C9C
		// (set) Token: 0x0600A724 RID: 42788 RVA: 0x0043BAA4 File Offset: 0x00439CA4
		internal bool TrustedForDelegation
		{
			get
			{
				return this.m_TrustedForDelegation;
			}
			set
			{
				this.m_TrustedForDelegation = value;
			}
		}

		// Token: 0x170032CC RID: 13004
		// (get) Token: 0x0600A725 RID: 42789 RVA: 0x0043BAAD File Offset: 0x00439CAD
		// (set) Token: 0x0600A726 RID: 42790 RVA: 0x0043BAB5 File Offset: 0x00439CB5
		internal List<string> ApplicationEndpointAuthorities
		{
			get
			{
				return this.m_ApplicationEndpointAuthorities;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_ApplicationEndpointAuthorities = value;
			}
		}

		// Token: 0x170032CD RID: 13005
		// (get) Token: 0x0600A727 RID: 42791 RVA: 0x0043BACC File Offset: 0x00439CCC
		// (set) Token: 0x0600A728 RID: 42792 RVA: 0x0043BAD4 File Offset: 0x00439CD4
		internal List<Uri> RedirectAddresses
		{
			get
			{
				return this.m_RedirectAddresses;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_RedirectAddresses = value;
			}
		}

		// Token: 0x04006093 RID: 24723
		private string m_ApplicationIdentifier;

		// Token: 0x04006094 RID: 24724
		private string m_DisplayName;

		// Token: 0x04006095 RID: 24725
		private SPApplicationPrincipalCredential m_ApplicationPrincipalCredential;

		// Token: 0x04006096 RID: 24726
		private bool m_TrustedForDelegation;

		// Token: 0x04006097 RID: 24727
		private List<string> m_ApplicationEndpointAuthorities;

		// Token: 0x04006098 RID: 24728
		private List<Uri> m_RedirectAddresses;
	}
}

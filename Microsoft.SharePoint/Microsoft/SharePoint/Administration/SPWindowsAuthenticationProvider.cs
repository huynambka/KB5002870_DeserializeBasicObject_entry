using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200077F RID: 1919
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWindowsAuthenticationProvider : SPAuthenticationProvider
	{
		// Token: 0x06004AE8 RID: 19176 RVA: 0x0024763B File Offset: 0x0024583B
		public SPWindowsAuthenticationProvider()
		{
			this.m_UseIntegratedAuthentication = true;
			this.m_DisableKerberos = true;
			this.m_ClaimProviderName = SPClaimProviderNames.ActiveDirectory;
		}

		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x06004AE9 RID: 19177 RVA: 0x0024765C File Offset: 0x0024585C
		internal override string Name
		{
			get
			{
				return "Windows";
			}
		}

		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x06004AEA RID: 19178 RVA: 0x00247664 File Offset: 0x00245864
		internal SPIisVirtualDirectory.AuthorizationFlags AuthorizationFlags
		{
			get
			{
				SPIisVirtualDirectory.AuthorizationFlags authorizationFlags = (SPIisVirtualDirectory.AuthorizationFlags)0;
				if (this.m_AllowAnonymous)
				{
					authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.Anonymous;
				}
				if (this.m_UseBasicAuthentication)
				{
					authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.Basic;
				}
				if (this.m_UseIntegratedAuthentication)
				{
					authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.NTLM;
				}
				return authorizationFlags;
			}
		}

		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x06004AEB RID: 19179 RVA: 0x00247698 File Offset: 0x00245898
		internal override object MarshalForAdminService
		{
			get
			{
				return new object[] { "SPWindowsAuthenticationProvider", this.m_AllowAnonymous, this.m_DisableKerberos, this.m_UseBasicAuthentication, this.m_UseIntegratedAuthentication };
			}
		}

		// Token: 0x17001498 RID: 5272
		// (get) Token: 0x06004AEC RID: 19180 RVA: 0x002476ED File Offset: 0x002458ED
		internal override IEqualityComparer<SPAuthenticationProvider> EqualityComparer
		{
			get
			{
				return new SPWindowsAuthenticationProvider.SPWindowsAuthenticationProviderCheck();
			}
		}

		// Token: 0x17001499 RID: 5273
		// (get) Token: 0x06004AED RID: 19181 RVA: 0x002476F4 File Offset: 0x002458F4
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("ClaimAuthenticationModeWindows", new object[0]);
			}
		}

		// Token: 0x1700149A RID: 5274
		// (get) Token: 0x06004AEE RID: 19182 RVA: 0x00247706 File Offset: 0x00245906
		// (set) Token: 0x06004AEF RID: 19183 RVA: 0x0024770E File Offset: 0x0024590E
		public override string ClaimProviderName
		{
			get
			{
				return this.m_ClaimProviderName;
			}
			set
			{
				this.m_ClaimProviderName = value;
			}
		}

		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x06004AF0 RID: 19184 RVA: 0x00247717 File Offset: 0x00245917
		// (set) Token: 0x06004AF1 RID: 19185 RVA: 0x0024771F File Offset: 0x0024591F
		public bool AllowAnonymous
		{
			get
			{
				return this.m_AllowAnonymous;
			}
			set
			{
				this.m_AllowAnonymous = value;
			}
		}

		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x06004AF2 RID: 19186 RVA: 0x00247728 File Offset: 0x00245928
		// (set) Token: 0x06004AF3 RID: 19187 RVA: 0x00247730 File Offset: 0x00245930
		public bool UseBasicAuthentication
		{
			get
			{
				return this.m_UseBasicAuthentication;
			}
			set
			{
				this.m_UseBasicAuthentication = value;
			}
		}

		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x06004AF4 RID: 19188 RVA: 0x00247739 File Offset: 0x00245939
		// (set) Token: 0x06004AF5 RID: 19189 RVA: 0x00247741 File Offset: 0x00245941
		public bool DisableKerberos
		{
			get
			{
				return this.m_DisableKerberos;
			}
			set
			{
				this.m_DisableKerberos = value;
			}
		}

		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x06004AF6 RID: 19190 RVA: 0x0024774A File Offset: 0x0024594A
		// (set) Token: 0x06004AF7 RID: 19191 RVA: 0x00247752 File Offset: 0x00245952
		public bool UseWindowsIntegratedAuthentication
		{
			get
			{
				return this.m_UseIntegratedAuthentication;
			}
			set
			{
				this.m_UseIntegratedAuthentication = value;
			}
		}

		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x06004AF8 RID: 19192 RVA: 0x0024775C File Offset: 0x0024595C
		public override Uri AuthenticationRedirectionUrl
		{
			get
			{
				return new Uri("/_windows/default.aspx", UriKind.Relative);
			}
		}

		// Token: 0x04002E66 RID: 11878
		[Persisted]
		private bool m_AllowAnonymous;

		// Token: 0x04002E67 RID: 11879
		[Persisted]
		private bool m_DisableKerberos;

		// Token: 0x04002E68 RID: 11880
		[Persisted]
		private bool m_UseBasicAuthentication;

		// Token: 0x04002E69 RID: 11881
		[Persisted]
		private bool m_UseIntegratedAuthentication;

		// Token: 0x04002E6A RID: 11882
		[Persisted]
		private string m_ClaimProviderName;

		// Token: 0x02000780 RID: 1920
		internal class SPWindowsAuthenticationProviderCheck : SPAuthenticationProvider.SPAuthenticationProviderCheck
		{
			// Token: 0x06004AF9 RID: 19193 RVA: 0x00247778 File Offset: 0x00245978
			public override bool Equals(SPAuthenticationProvider x, SPAuthenticationProvider y)
			{
				bool flag = base.Equals(x, y);
				if (!flag && x != null && y != null && x.GetType() == y.GetType() && x.GetType() == typeof(SPWindowsAuthenticationProvider))
				{
					flag = true;
				}
				return flag;
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200077D RID: 1917
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTrustedAuthenticationProvider : SPAuthenticationProvider
	{
		// Token: 0x06004ADB RID: 19163 RVA: 0x00247490 File Offset: 0x00245690
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPTrustedAuthenticationProvider()
		{
		}

		// Token: 0x06004ADC RID: 19164 RVA: 0x00247498 File Offset: 0x00245698
		public SPTrustedAuthenticationProvider(string providerName)
		{
			if (providerName == null)
			{
				throw new ArgumentNullException("providerName");
			}
			if (string.IsNullOrEmpty(providerName))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "providerName");
			}
			if (!SPOriginalIssuers.IsValidIssuerIdentifier(providerName))
			{
				throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument", new object[0]), "value");
			}
			SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
			SPTrustedLoginProviderCollection trustedLoginProviders = local.TrustedLoginProviders;
			if (null == trustedLoginProviders.GetProviderByName(providerName))
			{
				throw new ArgumentException(null, "providerName");
			}
			this.m_ProviderName = providerName;
		}

		// Token: 0x1700148D RID: 5261
		// (get) Token: 0x06004ADD RID: 19165 RVA: 0x0024752E File Offset: 0x0024572E
		internal override string Name
		{
			get
			{
				return "Trusted" + this.LoginProviderName;
			}
		}

		// Token: 0x1700148E RID: 5262
		// (get) Token: 0x06004ADE RID: 19166 RVA: 0x00247540 File Offset: 0x00245740
		internal override object MarshalForAdminService
		{
			get
			{
				return new object[] { "SPTrustedAuthenticationProvider", this.m_ProviderName };
			}
		}

		// Token: 0x1700148F RID: 5263
		// (get) Token: 0x06004ADF RID: 19167 RVA: 0x00247568 File Offset: 0x00245768
		internal SPTrustedLoginProvider LoginProvider
		{
			get
			{
				SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
				SPTrustedLoginProviderCollection trustedLoginProviders = local.TrustedLoginProviders;
				return trustedLoginProviders.GetProviderByName(this.m_ProviderName);
			}
		}

		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x06004AE0 RID: 19168 RVA: 0x0024758E File Offset: 0x0024578E
		internal override IEqualityComparer<SPAuthenticationProvider> EqualityComparer
		{
			get
			{
				return new SPTrustedAuthenticationProvider.SPTrustedAuthenticationProviderCheck();
			}
		}

		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x06004AE1 RID: 19169 RVA: 0x00247595 File Offset: 0x00245795
		public override string DisplayName
		{
			get
			{
				return this.LoginProviderName;
			}
		}

		// Token: 0x17001492 RID: 5266
		// (get) Token: 0x06004AE2 RID: 19170 RVA: 0x0024759D File Offset: 0x0024579D
		public string LoginProviderName
		{
			get
			{
				return this.m_ProviderName;
			}
		}

		// Token: 0x17001493 RID: 5267
		// (get) Token: 0x06004AE3 RID: 19171 RVA: 0x002475A5 File Offset: 0x002457A5
		// (set) Token: 0x06004AE4 RID: 19172 RVA: 0x002475B2 File Offset: 0x002457B2
		public override string ClaimProviderName
		{
			get
			{
				return this.LoginProvider.ClaimProviderName;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x06004AE5 RID: 19173 RVA: 0x002475BC File Offset: 0x002457BC
		public override Uri AuthenticationRedirectionUrl
		{
			get
			{
				return new Uri("/_trust/default.aspx?trust=" + SPHttpUtility.UrlKeyValueEncode(this.LoginProviderName), UriKind.Relative);
			}
		}

		// Token: 0x04002E65 RID: 11877
		[Persisted]
		private string m_ProviderName;

		// Token: 0x0200077E RID: 1918
		internal class SPTrustedAuthenticationProviderCheck : SPAuthenticationProvider.SPAuthenticationProviderCheck
		{
			// Token: 0x06004AE6 RID: 19174 RVA: 0x002475E8 File Offset: 0x002457E8
			public override bool Equals(SPAuthenticationProvider x, SPAuthenticationProvider y)
			{
				bool flag = base.Equals(x, y);
				if (!flag)
				{
					SPTrustedAuthenticationProvider sptrustedAuthenticationProvider = x as SPTrustedAuthenticationProvider;
					SPTrustedAuthenticationProvider sptrustedAuthenticationProvider2 = y as SPTrustedAuthenticationProvider;
					if (sptrustedAuthenticationProvider != null && sptrustedAuthenticationProvider2 != null && sptrustedAuthenticationProvider.LoginProviderName != null && string.Equals(sptrustedAuthenticationProvider.LoginProviderName, sptrustedAuthenticationProvider2.LoginProviderName))
					{
						flag = true;
					}
				}
				return flag;
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200077B RID: 1915
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFormsAuthenticationProvider : SPAuthenticationProvider
	{
		// Token: 0x06004ACC RID: 19148 RVA: 0x00247333 File Offset: 0x00245533
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPFormsAuthenticationProvider()
		{
		}

		// Token: 0x06004ACD RID: 19149 RVA: 0x0024733B File Offset: 0x0024553B
		public SPFormsAuthenticationProvider(string membershipProvider, string roleProvider)
		{
			this.MembershipProvider = membershipProvider;
			this.RoleProvider = roleProvider;
			this.m_ClaimProviderName = SPClaimProviderNames.Forms;
		}

		// Token: 0x17001485 RID: 5253
		// (get) Token: 0x06004ACE RID: 19150 RVA: 0x0024735C File Offset: 0x0024555C
		internal override string Name
		{
			get
			{
				return "Forms";
			}
		}

		// Token: 0x17001486 RID: 5254
		// (get) Token: 0x06004ACF RID: 19151 RVA: 0x00247364 File Offset: 0x00245564
		internal override object MarshalForAdminService
		{
			get
			{
				return new object[] { "SPFormsAuthenticationProvider", this.m_MembershipProvider, this.m_RoleManager };
			}
		}

		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x06004AD0 RID: 19152 RVA: 0x00247393 File Offset: 0x00245593
		internal override IEqualityComparer<SPAuthenticationProvider> EqualityComparer
		{
			get
			{
				return new SPFormsAuthenticationProvider.SPFormsAuthenticationProviderCheck();
			}
		}

		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x06004AD1 RID: 19153 RVA: 0x0024739A File Offset: 0x0024559A
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("ClaimAuthenticationModeForms", new object[0]);
			}
		}

		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x06004AD2 RID: 19154 RVA: 0x002473AC File Offset: 0x002455AC
		// (set) Token: 0x06004AD3 RID: 19155 RVA: 0x002473B4 File Offset: 0x002455B4
		public string MembershipProvider
		{
			get
			{
				return this.m_MembershipProvider;
			}
			set
			{
				SPIisSettings.ValidateProviderName(value);
				if (!SPOriginalIssuers.IsValidIssuerIdentifier(value))
				{
					throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument", new object[0]), "value");
				}
				this.m_MembershipProvider = value;
			}
		}

		// Token: 0x1700148A RID: 5258
		// (get) Token: 0x06004AD4 RID: 19156 RVA: 0x002473E6 File Offset: 0x002455E6
		// (set) Token: 0x06004AD5 RID: 19157 RVA: 0x002473EE File Offset: 0x002455EE
		public string RoleProvider
		{
			get
			{
				return this.m_RoleManager;
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					SPIisSettings.ValidateProviderName(value);
					if (!SPOriginalIssuers.IsValidIssuerIdentifier(value))
					{
						throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument", new object[0]), "value");
					}
				}
				this.m_RoleManager = value;
			}
		}

		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x06004AD6 RID: 19158 RVA: 0x00247428 File Offset: 0x00245628
		// (set) Token: 0x06004AD7 RID: 19159 RVA: 0x00247430 File Offset: 0x00245630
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

		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x06004AD8 RID: 19160 RVA: 0x0024743C File Offset: 0x0024563C
		public override Uri AuthenticationRedirectionUrl
		{
			get
			{
				return new Uri("/_forms/default.aspx", UriKind.Relative);
			}
		}

		// Token: 0x04002E62 RID: 11874
		[Persisted]
		private string m_MembershipProvider;

		// Token: 0x04002E63 RID: 11875
		[Persisted]
		private string m_RoleManager;

		// Token: 0x04002E64 RID: 11876
		[Persisted]
		private string m_ClaimProviderName;

		// Token: 0x0200077C RID: 1916
		internal class SPFormsAuthenticationProviderCheck : SPAuthenticationProvider.SPAuthenticationProviderCheck
		{
			// Token: 0x06004AD9 RID: 19161 RVA: 0x00247458 File Offset: 0x00245658
			public override bool Equals(SPAuthenticationProvider x, SPAuthenticationProvider y)
			{
				bool flag = base.Equals(x, y);
				if (!flag)
				{
					SPFormsAuthenticationProvider spformsAuthenticationProvider = x as SPFormsAuthenticationProvider;
					SPFormsAuthenticationProvider spformsAuthenticationProvider2 = y as SPFormsAuthenticationProvider;
					if (spformsAuthenticationProvider != null && spformsAuthenticationProvider2 != null)
					{
						flag = true;
					}
				}
				return flag;
			}
		}
	}
}

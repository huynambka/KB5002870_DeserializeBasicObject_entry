using System;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001038 RID: 4152
	public abstract class SPTrustedCustomClaimProvider : SPClaimProvider
	{
		// Token: 0x0600A84E RID: 43086 RVA: 0x004415CE File Offset: 0x0043F7CE
		protected SPTrustedCustomClaimProvider(string displayName, SPTrustedLoginProvider trustedLoginProvider)
			: base(displayName)
		{
			if (null == trustedLoginProvider)
			{
				throw new ArgumentNullException("trustedLoginProvider");
			}
			this.m_TrustedLoginProvider = trustedLoginProvider;
		}

		// Token: 0x17003313 RID: 13075
		// (get) Token: 0x0600A84F RID: 43087 RVA: 0x004415F4 File Offset: 0x0043F7F4
		public override string Name
		{
			get
			{
				return this.m_TrustedLoginProvider.Name;
			}
		}

		// Token: 0x17003314 RID: 13076
		// (get) Token: 0x0600A850 RID: 43088 RVA: 0x0044160E File Offset: 0x0043F80E
		protected SPTrustedLoginProvider TrustedLoginProvider
		{
			get
			{
				return this.m_TrustedLoginProvider;
			}
		}

		// Token: 0x040060CA RID: 24778
		private SPTrustedLoginProvider m_TrustedLoginProvider;
	}
}

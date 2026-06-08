using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200166C RID: 5740
	public sealed class SPSiteAppPrincipalInfo
	{
		// Token: 0x0600E8FF RID: 59647 RVA: 0x005B211F File Offset: 0x005B031F
		internal SPSiteAppPrincipalInfo(int id, string identityClaim, string displayName)
		{
			this.m_id = id;
			this.m_identityClaim = identityClaim;
			this.m_displayName = displayName;
		}

		// Token: 0x1700472F RID: 18223
		// (get) Token: 0x0600E900 RID: 59648 RVA: 0x005B213C File Offset: 0x005B033C
		public int Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17004730 RID: 18224
		// (get) Token: 0x0600E901 RID: 59649 RVA: 0x005B2144 File Offset: 0x005B0344
		public string EncodedIdentityClaim
		{
			get
			{
				return this.m_identityClaim;
			}
		}

		// Token: 0x17004731 RID: 18225
		// (get) Token: 0x0600E902 RID: 59650 RVA: 0x005B214C File Offset: 0x005B034C
		public string DisplayName
		{
			get
			{
				return this.m_displayName;
			}
		}

		// Token: 0x04009282 RID: 37506
		private int m_id;

		// Token: 0x04009283 RID: 37507
		private string m_identityClaim;

		// Token: 0x04009284 RID: 37508
		private string m_displayName;
	}
}

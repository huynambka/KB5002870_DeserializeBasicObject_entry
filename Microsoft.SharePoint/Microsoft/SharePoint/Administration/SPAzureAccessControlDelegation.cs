using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000382 RID: 898
	internal sealed class SPAzureAccessControlDelegation
	{
		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06002A96 RID: 10902 RVA: 0x001ED331 File Offset: 0x001EB531
		// (set) Token: 0x06002A97 RID: 10903 RVA: 0x001ED339 File Offset: 0x001EB539
		public string ClientId
		{
			get
			{
				return this.m_ClientId;
			}
			set
			{
				this.m_ClientId = value;
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06002A98 RID: 10904 RVA: 0x001ED342 File Offset: 0x001EB542
		// (set) Token: 0x06002A99 RID: 10905 RVA: 0x001ED34A File Offset: 0x001EB54A
		public string NameId
		{
			get
			{
				return this.m_NameId;
			}
			set
			{
				this.m_NameId = value;
			}
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06002A9A RID: 10906 RVA: 0x001ED353 File Offset: 0x001EB553
		// (set) Token: 0x06002A9B RID: 10907 RVA: 0x001ED35B File Offset: 0x001EB55B
		public string IdentityProvider
		{
			get
			{
				return this.m_IdentityProvider;
			}
			set
			{
				this.m_IdentityProvider = value;
			}
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06002A9C RID: 10908 RVA: 0x001ED364 File Offset: 0x001EB564
		// (set) Token: 0x06002A9D RID: 10909 RVA: 0x001ED36C File Offset: 0x001EB56C
		public string AuthorizationCode
		{
			get
			{
				return this.m_AuthorizationCode;
			}
			set
			{
				this.m_AuthorizationCode = value;
			}
		}

		// Token: 0x04001FA7 RID: 8103
		private string m_ClientId;

		// Token: 0x04001FA8 RID: 8104
		private string m_NameId;

		// Token: 0x04001FA9 RID: 8105
		private string m_IdentityProvider;

		// Token: 0x04001FAA RID: 8106
		private string m_AuthorizationCode;
	}
}

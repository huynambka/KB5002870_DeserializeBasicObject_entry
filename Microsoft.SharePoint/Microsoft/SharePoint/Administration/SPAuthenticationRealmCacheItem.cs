using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200037C RID: 892
	internal sealed class SPAuthenticationRealmCacheItem
	{
		// Token: 0x06002A7D RID: 10877 RVA: 0x001ECC66 File Offset: 0x001EAE66
		public SPAuthenticationRealmCacheItem(string realm)
		{
			this.Realm = realm;
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06002A7E RID: 10878 RVA: 0x001ECC75 File Offset: 0x001EAE75
		// (set) Token: 0x06002A7F RID: 10879 RVA: 0x001ECC7D File Offset: 0x001EAE7D
		public string Realm
		{
			get
			{
				return this.m_Realm;
			}
			private set
			{
				this.m_Realm = value;
			}
		}

		// Token: 0x04001F82 RID: 8066
		private string m_Realm;
	}
}

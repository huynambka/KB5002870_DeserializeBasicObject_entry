using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007A9 RID: 1961
	internal class SPSiteUpgradeSessionRecord
	{
		// Token: 0x06004C1A RID: 19482 RVA: 0x0024E560 File Offset: 0x0024C760
		public SPSiteUpgradeSessionRecord()
		{
			this.m_SiteId = Guid.Empty;
			this.m_SessionId = Guid.Empty;
		}

		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x06004C1B RID: 19483 RVA: 0x0024E57E File Offset: 0x0024C77E
		// (set) Token: 0x06004C1C RID: 19484 RVA: 0x0024E586 File Offset: 0x0024C786
		public Guid SiteId
		{
			get
			{
				return this.m_SiteId;
			}
			set
			{
				this.m_SiteId = value;
			}
		}

		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x06004C1D RID: 19485 RVA: 0x0024E58F File Offset: 0x0024C78F
		// (set) Token: 0x06004C1E RID: 19486 RVA: 0x0024E597 File Offset: 0x0024C797
		public Guid SessionId
		{
			get
			{
				return this.m_SessionId;
			}
			set
			{
				this.m_SessionId = value;
			}
		}

		// Token: 0x04002F04 RID: 12036
		private Guid m_SiteId;

		// Token: 0x04002F05 RID: 12037
		private Guid m_SessionId;
	}
}

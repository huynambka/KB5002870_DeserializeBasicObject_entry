using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FB7 RID: 8119
	internal class RawSiteKeyInfo
	{
		// Token: 0x17006072 RID: 24690
		// (get) Token: 0x060140A6 RID: 82086 RVA: 0x007C3952 File Offset: 0x007C1B52
		// (set) Token: 0x060140A7 RID: 82087 RVA: 0x007C395A File Offset: 0x007C1B5A
		public byte[] SiteKeyLocatorBytes { get; private set; }

		// Token: 0x17006073 RID: 24691
		// (get) Token: 0x060140A8 RID: 82088 RVA: 0x007C3963 File Offset: 0x007C1B63
		// (set) Token: 0x060140A9 RID: 82089 RVA: 0x007C396B File Offset: 0x007C1B6B
		public Guid SiteId { get; private set; }

		// Token: 0x17006074 RID: 24692
		// (get) Token: 0x060140AA RID: 82090 RVA: 0x007C3974 File Offset: 0x007C1B74
		// (set) Token: 0x060140AB RID: 82091 RVA: 0x007C397C File Offset: 0x007C1B7C
		public Guid TenantKeyId { get; private set; }

		// Token: 0x060140AC RID: 82092 RVA: 0x007C3985 File Offset: 0x007C1B85
		public RawSiteKeyInfo(Guid siteId, byte[] siteKeyLocatorBytes, Guid tenantKeyId)
		{
			this.SiteId = siteId;
			this.SiteKeyLocatorBytes = siteKeyLocatorBytes;
			this.TenantKeyId = tenantKeyId;
		}
	}
}

using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000915 RID: 2325
	internal struct PendingDLRecord
	{
		// Token: 0x0600608F RID: 24719 RVA: 0x002DC854 File Offset: 0x002DAA54
		public PendingDLRecord(Guid siteId, Guid webId, string groupName)
		{
			this.SiteId = siteId;
			this.WebId = webId;
			this.GroupName = groupName;
		}

		// Token: 0x040039C8 RID: 14792
		public Guid SiteId;

		// Token: 0x040039C9 RID: 14793
		public Guid WebId;

		// Token: 0x040039CA RID: 14794
		public string GroupName;
	}
}

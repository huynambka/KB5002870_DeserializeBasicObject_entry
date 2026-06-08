using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200122F RID: 4655
	internal struct SPSolutionResourceUsageDatabaseKey
	{
		// Token: 0x0600B888 RID: 47240 RVA: 0x004ADB58 File Offset: 0x004ABD58
		public SPSolutionResourceUsageDatabaseKey(SPSolutionResourceUsageRecord record)
		{
			this.SiteId = record.SiteId;
			this.SolutionId = record.SolutionId;
			this.ResourceId = record.ResourceId;
		}

		// Token: 0x04006D1B RID: 27931
		public Guid SiteId;

		// Token: 0x04006D1C RID: 27932
		public Guid SolutionId;

		// Token: 0x04006D1D RID: 27933
		public Guid ResourceId;
	}
}

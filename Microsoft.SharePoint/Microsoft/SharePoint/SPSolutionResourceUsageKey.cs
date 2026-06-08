using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001231 RID: 4657
	internal struct SPSolutionResourceUsageKey
	{
		// Token: 0x0600B893 RID: 47251 RVA: 0x004AE1E4 File Offset: 0x004AC3E4
		public SPSolutionResourceUsageKey(SPSolutionResourceUsageRecord record)
		{
			this.SiteId = record.SiteId;
			this.SolutionId = record.SolutionId;
		}

		// Token: 0x04006D28 RID: 27944
		public Guid SiteId;

		// Token: 0x04006D29 RID: 27945
		public Guid SolutionId;
	}
}

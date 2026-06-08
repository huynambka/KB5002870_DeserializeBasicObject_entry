using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001232 RID: 4658
	internal struct SPSiteResourceUsageWarningRecord
	{
		// Token: 0x04006D2A RID: 27946
		public Guid SiteId;

		// Token: 0x04006D2B RID: 27947
		public int Flags;

		// Token: 0x04006D2C RID: 27948
		public double CurrentResourceUsage;

		// Token: 0x04006D2D RID: 27949
		public double AverageResourceUsage;

		// Token: 0x04006D2E RID: 27950
		public double ResourceUsageWarning;

		// Token: 0x04006D2F RID: 27951
		public double ResourceUsageMaximum;
	}
}

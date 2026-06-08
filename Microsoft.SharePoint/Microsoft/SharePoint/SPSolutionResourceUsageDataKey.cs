using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200122D RID: 4653
	internal struct SPSolutionResourceUsageDataKey
	{
		// Token: 0x0600B883 RID: 47235 RVA: 0x004AD7EC File Offset: 0x004AB9EC
		public SPSolutionResourceUsageDataKey(SPSolutionResourceUsageRecord record)
		{
			this.SolutionId = record.SolutionId;
			this.ResourceId = record.ResourceId;
		}

		// Token: 0x04006D17 RID: 27927
		public Guid SolutionId;

		// Token: 0x04006D18 RID: 27928
		public Guid ResourceId;
	}
}

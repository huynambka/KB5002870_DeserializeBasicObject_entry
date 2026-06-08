using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002153 RID: 8531
	internal interface IDateTimeProvider
	{
		// Token: 0x1700641A RID: 25626
		// (get) Token: 0x06014DE0 RID: 85472
		DateTime UtcNow { get; }

		// Token: 0x1700641B RID: 25627
		// (get) Token: 0x06014DE1 RID: 85473
		DateTime Now { get; }
	}
}

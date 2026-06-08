using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001191 RID: 4497
	[Obsolete("Use V3 style events")]
	public enum SPListEventType
	{
		// Token: 0x04006765 RID: 26469
		Invalid = -1,
		// Token: 0x04006766 RID: 26470
		Insert,
		// Token: 0x04006767 RID: 26471
		Update,
		// Token: 0x04006768 RID: 26472
		Delete,
		// Token: 0x04006769 RID: 26473
		Move,
		// Token: 0x0400676A RID: 26474
		Copy,
		// Token: 0x0400676B RID: 26475
		CheckIn,
		// Token: 0x0400676C RID: 26476
		CheckOut,
		// Token: 0x0400676D RID: 26477
		UncheckOut
	}
}

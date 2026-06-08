using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200271E RID: 10014
	public enum SPScaleoutDatabaseInconsistencyType
	{
		// Token: 0x0400F57E RID: 62846
		Overlap,
		// Token: 0x0400F57F RID: 62847
		Gap,
		// Token: 0x0400F580 RID: 62848
		ReadOnlySubRange,
		// Token: 0x0400F581 RID: 62849
		ChangingSubRange,
		// Token: 0x0400F582 RID: 62850
		DeletedSubRange
	}
}

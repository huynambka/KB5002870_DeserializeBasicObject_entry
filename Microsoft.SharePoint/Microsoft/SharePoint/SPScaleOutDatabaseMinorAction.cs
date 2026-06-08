using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02002721 RID: 10017
	public enum SPScaleOutDatabaseMinorAction
	{
		// Token: 0x0400F597 RID: 62871
		SubRangeMarkedReadWrite,
		// Token: 0x0400F598 RID: 62872
		SubRangeMarkedReadOnly,
		// Token: 0x0400F599 RID: 62873
		SubRangeMarkedChanging,
		// Token: 0x0400F59A RID: 62874
		SubRangeMarkedDeleted,
		// Token: 0x0400F59B RID: 62875
		RangedExtended,
		// Token: 0x0400F59C RID: 62876
		DeletedSubRangeCleared
	}
}

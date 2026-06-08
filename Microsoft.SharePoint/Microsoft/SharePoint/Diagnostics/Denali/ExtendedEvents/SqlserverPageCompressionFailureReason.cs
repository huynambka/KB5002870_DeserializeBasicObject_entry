using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027DD RID: 10205
	internal enum SqlserverPageCompressionFailureReason
	{
		// Token: 0x0400FE5D RID: 65117
		PageModCountBelowThreshold = 1,
		// Token: 0x0400FE5E RID: 65118
		OnlyOneRecordFound,
		// Token: 0x0400FE5F RID: 65119
		NewGeneratedInfoSameAsOld,
		// Token: 0x0400FE60 RID: 65120
		NoSpaceSavings
	}
}

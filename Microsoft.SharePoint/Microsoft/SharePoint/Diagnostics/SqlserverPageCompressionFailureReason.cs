using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ABB RID: 10939
	internal enum SqlserverPageCompressionFailureReason
	{
		// Token: 0x040115B4 RID: 71092
		PageModCountBelowThreshold = 1,
		// Token: 0x040115B5 RID: 71093
		OnlyOneRecordFound,
		// Token: 0x040115B6 RID: 71094
		NewGeneratedInfoSameAsOld,
		// Token: 0x040115B7 RID: 71095
		NoSpaceSavings
	}
}

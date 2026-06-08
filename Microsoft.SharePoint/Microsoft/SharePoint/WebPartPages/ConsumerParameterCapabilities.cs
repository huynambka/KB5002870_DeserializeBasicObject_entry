using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FF0 RID: 12272
	[Flags]
	public enum ConsumerParameterCapabilities
	{
		// Token: 0x04018EB7 RID: 102071
		SupportsSingleValue = 0,
		// Token: 0x04018EB8 RID: 102072
		SupportsAllValue = 1,
		// Token: 0x04018EB9 RID: 102073
		SupportsEmptyValue = 2,
		// Token: 0x04018EBA RID: 102074
		SupportsMultipleValues = 4
	}
}

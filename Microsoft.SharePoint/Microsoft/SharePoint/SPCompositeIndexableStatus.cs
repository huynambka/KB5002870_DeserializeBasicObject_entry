using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001489 RID: 5257
	[SubsetCallableType]
	public enum SPCompositeIndexableStatus
	{
		// Token: 0x040086AE RID: 34478
		NotCompositeIndexable,
		// Token: 0x040086AF RID: 34479
		AsLastFieldInIndex,
		// Token: 0x040086B0 RID: 34480
		AsAnyFieldInIndex
	}
}

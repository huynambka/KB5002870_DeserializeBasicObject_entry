using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x0200270E RID: 9998
	internal interface ISPScaleOutDatabaseMapProvider
	{
		// Token: 0x060181D2 RID: 98770
		IList<SPScaleOutDatabaseMapEntry> GetScaleOutDatabaseMap();

		// Token: 0x17007447 RID: 29767
		// (get) Token: 0x060181D3 RID: 98771
		Guid Id { get; }
	}
}

using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016E4 RID: 5860
	[ClientCallableType(Name = "UserCustomActionScope")]
	[SubsetCallableType]
	public enum SPUserCustomActionScope
	{
		// Token: 0x04009596 RID: 38294
		Unknown,
		// Token: 0x04009597 RID: 38295
		Site = 2,
		// Token: 0x04009598 RID: 38296
		Web,
		// Token: 0x04009599 RID: 38297
		List
	}
}

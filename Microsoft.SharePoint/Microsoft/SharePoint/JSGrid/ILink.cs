using System;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C25 RID: 7205
	public interface ILink
	{
		// Token: 0x1700570E RID: 22286
		// (get) Token: 0x06011D9F RID: 73119
		object Key { get; }

		// Token: 0x1700570F RID: 22287
		// (get) Token: 0x06011DA0 RID: 73120
		LinkType Type { get; }
	}
}

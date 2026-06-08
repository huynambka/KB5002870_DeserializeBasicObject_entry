using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Session
{
	// Token: 0x02001EF6 RID: 7926
	internal interface ISiteSession : ISiteSessionMeta
	{
		// Token: 0x17005F14 RID: 24340
		// (get) Token: 0x06013A68 RID: 80488
		IEnumerable<SiteSessionItemCategory> Categories { get; }

		// Token: 0x17005F15 RID: 24341
		// (get) Token: 0x06013A69 RID: 80489
		IEnumerable<ISiteSessionItem> Items { get; }

		// Token: 0x06013A6A RID: 80490
		bool TryGet(SiteSessionItemCategory category, Guid key, out ISiteSessionItem item);

		// Token: 0x06013A6B RID: 80491
		bool TryGet(SiteSessionItemCategory category, out IList<ISiteSessionItem> items);

		// Token: 0x06013A6C RID: 80492
		void Set(ISiteSessionItem item);

		// Token: 0x06013A6D RID: 80493
		void Set(IEnumerable<ISiteSessionItem> items);

		// Token: 0x06013A6E RID: 80494
		bool Remove(SiteSessionItemCategory category, Guid key);

		// Token: 0x06013A6F RID: 80495
		bool Remove(ISiteSessionItem item);

		// Token: 0x06013A70 RID: 80496
		void Remove(IEnumerable<ISiteSessionItem> items);

		// Token: 0x06013A71 RID: 80497
		void Clear(SiteSessionItemCategory category);

		// Token: 0x06013A72 RID: 80498
		void ClearAllItems();
	}
}

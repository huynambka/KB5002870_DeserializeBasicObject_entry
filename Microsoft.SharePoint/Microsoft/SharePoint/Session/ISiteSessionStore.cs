using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Session
{
	// Token: 0x02001EF9 RID: 7929
	internal interface ISiteSessionStore
	{
		// Token: 0x06013A8F RID: 80527
		bool TryGet(string sessionId, out ISiteSession siteSession);

		// Token: 0x06013A90 RID: 80528
		void Set(ISiteSession siteSession);

		// Token: 0x06013A91 RID: 80529
		void Remove(ISiteSession siteSession);

		// Token: 0x06013A92 RID: 80530
		void RemoveFromAllSessions(SiteSessionItemCategory category, Guid key);

		// Token: 0x06013A93 RID: 80531
		void Merge(ISiteSessionMeta siteSessionMeta, IEnumerable<ISiteSessionItem> itemsToBeUpdated, IEnumerable<ISiteSessionItem> itemsToBeDeleted);
	}
}

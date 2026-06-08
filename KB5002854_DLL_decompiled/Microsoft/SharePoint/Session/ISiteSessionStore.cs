using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Session;

internal interface ISiteSessionStore
{
	bool TryGet(string sessionId, out ISiteSession siteSession);

	void Set(ISiteSession siteSession);

	void Remove(ISiteSession siteSession);

	void RemoveFromAllSessions(SiteSessionItemCategory category, Guid key);

	void Merge(ISiteSessionMeta siteSessionMeta, IEnumerable<ISiteSessionItem> itemsToBeUpdated, IEnumerable<ISiteSessionItem> itemsToBeDeleted);
}

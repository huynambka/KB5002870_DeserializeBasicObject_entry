using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Session;

internal interface ISiteSession : ISiteSessionMeta
{
	IEnumerable<SiteSessionItemCategory> Categories { get; }

	IEnumerable<ISiteSessionItem> Items { get; }

	bool TryGet(SiteSessionItemCategory category, Guid key, out ISiteSessionItem item);

	bool TryGet(SiteSessionItemCategory category, out IList<ISiteSessionItem> items);

	void Set(ISiteSessionItem item);

	void Set(IEnumerable<ISiteSessionItem> items);

	bool Remove(SiteSessionItemCategory category, Guid key);

	bool Remove(ISiteSessionItem item);

	void Remove(IEnumerable<ISiteSessionItem> items);

	void Clear(SiteSessionItemCategory category);

	void ClearAllItems();
}

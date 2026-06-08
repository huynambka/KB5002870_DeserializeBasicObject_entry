using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Connector;

public interface ISmartContainer : IContainer, IIndexableItem, IDisposable
{
	long GetDeletedCount();

	IEnumerator<IItemInfo> EnumerateChangedItems(DateTime modifiedSince, bool idsOnly);

	IEnumerator<IItemInfo> EnumerateFolders();
}

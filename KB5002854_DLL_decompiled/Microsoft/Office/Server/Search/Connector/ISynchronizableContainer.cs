using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Connector;

public interface ISynchronizableContainer : IContainer, IIndexableItem, IDisposable
{
	byte[] SynchronizationCookie { get; set; }

	IEnumerator<IItemChangeInfo> EnumerateChanges();
}

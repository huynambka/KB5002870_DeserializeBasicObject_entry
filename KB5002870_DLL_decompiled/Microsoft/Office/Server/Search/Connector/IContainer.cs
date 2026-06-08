using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Connector;

public interface IContainer : IIndexableItem, IDisposable
{
	IList<IField> GetFields();

	IEnumerator<IItemInfo> Enumerate(bool idsOnly);
}

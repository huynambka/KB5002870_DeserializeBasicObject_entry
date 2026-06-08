using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Office.Access.Server;

internal class UniqueList<TValue> : KeyedCollection<TValue, TValue>
{
	public UniqueList()
		: base((IEqualityComparer<TValue>)EqualityComparer<TValue>.Default, -1)
	{
	}

	protected override TValue GetKeyForItem(TValue item)
	{
		return item;
	}
}

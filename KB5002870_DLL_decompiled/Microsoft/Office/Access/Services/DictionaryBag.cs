using System.Collections.Generic;

namespace Microsoft.Office.Access.Services;

internal sealed class DictionaryBag<TKey, TValue> : BagBase<TKey, TValue>
{
	internal DictionaryBag()
		: base((IDictionary<TKey, ICollection<TValue>>)new Dictionary<TKey, ICollection<TValue>>())
	{
	}

	internal DictionaryBag(IEqualityComparer<TKey> comparer)
		: base((IDictionary<TKey, ICollection<TValue>>)new Dictionary<TKey, ICollection<TValue>>(comparer))
	{
	}

	protected override ICollection<TValue> CreateValueContainer()
	{
		return new LinkedList<TValue>();
	}
}

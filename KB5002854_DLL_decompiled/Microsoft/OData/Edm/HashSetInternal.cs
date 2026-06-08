using System.Collections;
using System.Collections.Generic;

namespace Microsoft.OData.Edm;

internal class HashSetInternal<T> : IEnumerable<T>, IEnumerable
{
	private readonly Dictionary<T, object> wrappedDictionary;

	public HashSetInternal()
	{
		wrappedDictionary = new Dictionary<T, object>();
	}

	public bool Add(T thingToAdd)
	{
		if (wrappedDictionary.ContainsKey(thingToAdd))
		{
			return false;
		}
		wrappedDictionary[thingToAdd] = null;
		return true;
	}

	public bool Contains(T item)
	{
		return wrappedDictionary.ContainsKey(item);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IEnumerator<T> GetEnumerator()
	{
		return wrappedDictionary.Keys.GetEnumerator();
	}

	public void Remove(T item)
	{
		wrappedDictionary.Remove(item);
	}
}

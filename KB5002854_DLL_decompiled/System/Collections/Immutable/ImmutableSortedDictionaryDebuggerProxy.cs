using System.Collections.Generic;
using System.Diagnostics;
using Validation;

namespace System.Collections.Immutable;

internal class ImmutableSortedDictionaryDebuggerProxy<TKey, TValue>
{
	private readonly ImmutableSortedDictionary<TKey, TValue> _map;

	private KeyValuePair<TKey, TValue>[] _contents;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public KeyValuePair<TKey, TValue>[] Contents
	{
		get
		{
			if (_contents == null)
			{
				_contents = _map.ToArray(_map.Count);
			}
			return _contents;
		}
	}

	public ImmutableSortedDictionaryDebuggerProxy(ImmutableSortedDictionary<TKey, TValue> map)
	{
		Requires.NotNull(map, "map");
		_map = map;
	}
}

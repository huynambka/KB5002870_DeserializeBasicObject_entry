using System;

namespace Microsoft.Office.Web.Common.CrossCompiled.Collections;

public class MemoizedLookup<TKey, TValue> : IMemoizedLookup<TKey, TValue>
{
	private readonly IXDictionary<TKey, TValue> _memoizedResults;

	private readonly Func<TKey, TValue> _findObjectLookup;

	public TValue this[TKey key]
	{
		get
		{
			if (!_memoizedResults.TryGetValue(key, out var value))
			{
				value = _findObjectLookup(key);
				_memoizedResults[key] = value;
			}
			return value;
		}
	}

	public MemoizedLookup(Func<TKey, TValue> findObjectDelegate)
	{
		_memoizedResults = new XDictionary<TKey, TValue>();
		_findObjectLookup = findObjectDelegate;
	}
}

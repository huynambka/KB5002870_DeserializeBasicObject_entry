using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public class KeyInKeyValuePairComparer<TKey, TValue> : IComparer<KeyValuePair<TKey, TValue>> where TKey : IComparable<TKey>
{
	public static readonly IComparer<KeyValuePair<TKey, TValue>> Comparer = new KeyInKeyValuePairComparer<TKey, TValue>();

	public int Compare(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y)
	{
		return x.Key.CompareTo(y.Key);
	}
}

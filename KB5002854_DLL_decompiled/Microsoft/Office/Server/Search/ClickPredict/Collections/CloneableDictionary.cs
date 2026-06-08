using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.ClickPredict.Collections;

public class CloneableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ICloneable<CloneableDictionary<TKey, TValue>>
{
	private Converter<TValue, TValue> valueCopier;

	public CloneableDictionary(Converter<TValue, TValue> valueCopier)
	{
		this.valueCopier = valueCopier;
	}

	public CloneableDictionary()
		: this((Converter<TValue, TValue>)((TValue x) => x))
	{
	}

	public CloneableDictionary<TKey, TValue> Clone()
	{
		CloneableDictionary<TKey, TValue> cloneableDictionary = new CloneableDictionary<TKey, TValue>(valueCopier);
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<TKey, TValue> current = enumerator.Current;
			cloneableDictionary.Add(current.Key, valueCopier(current.Value));
		}
		return cloneableDictionary;
	}
}

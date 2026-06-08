using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public class WeakRefSingletonDictionary<TType, TLookup> where TType : class
{
	private readonly Dictionary<TLookup, WeakReference<TType>> _dictionary = new Dictionary<TLookup, WeakReference<TType>>();

	public TType Get(TLookup lookup, Func<TType> create)
	{
		lock (_dictionary)
		{
			TType target;
			if (_dictionary.TryGetValue(lookup, out var value))
			{
				if (value.TryGetTarget(out target))
				{
					return target;
				}
				_dictionary.Remove(lookup);
			}
			target = create();
			_dictionary.Add(lookup, new WeakReference<TType>(target));
			return target;
		}
	}

	public IList<TType> GetSingletons()
	{
		lock (_dictionary)
		{
			List<TType> list = new List<TType>(_dictionary.Count);
			foreach (WeakReference<TType> value in _dictionary.Values)
			{
				if (value.TryGetTarget(out var target))
				{
					list.Add(target);
				}
			}
			return list;
		}
	}

	public void Update(TType instance, TLookup newLookupValue)
	{
		lock (_dictionary)
		{
			foreach (KeyValuePair<TLookup, WeakReference<TType>> item in _dictionary)
			{
				if (item.Value.TryGetTarget(out var target) && object.ReferenceEquals(instance, target))
				{
					if (!EqualityComparer<TLookup>.Default.Equals(item.Key, newLookupValue))
					{
						_dictionary.Add(newLookupValue, new WeakReference<TType>(instance));
						_dictionary.Remove(item.Key);
					}
					break;
				}
			}
		}
	}
}

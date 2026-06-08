using System;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Collections;

public class WeakRefInstanceList<TType> where TType : class
{
	private readonly List<WeakReference<TType>> _list = new List<WeakReference<TType>>();

	public int MaxCount => _list.Count;

	public void Add(TType obj)
	{
		_list.Add(new WeakReference<TType>(obj));
	}

	public void Remove(TType obj)
	{
		_list.Remove((WeakReference<TType> x) => !x.TryGetTarget(out var target) || object.ReferenceEquals(target, obj));
	}

	public IList<TType> GetInstances()
	{
		if (_list.Count == 0)
		{
			return new TType[0];
		}
		List<TType> list = new List<TType>(_list.Count);
		bool flag = false;
		foreach (WeakReference<TType> item in _list)
		{
			if (item.TryGetTarget(out var target))
			{
				list.Add(target);
			}
			else
			{
				flag = true;
			}
		}
		if (flag)
		{
			_list.Clear();
			_list.AddRange(list.Select((TType x) => new WeakReference<TType>(x)));
		}
		return list;
	}

	public bool Any(Predicate<TType> predicate)
	{
		foreach (WeakReference<TType> item in _list)
		{
			if (item.TryGetTarget(out var target) && predicate(target))
			{
				return true;
			}
		}
		return false;
	}

	public bool Contains(TType instance)
	{
		return Any((TType x) => object.ReferenceEquals(x, instance));
	}
}

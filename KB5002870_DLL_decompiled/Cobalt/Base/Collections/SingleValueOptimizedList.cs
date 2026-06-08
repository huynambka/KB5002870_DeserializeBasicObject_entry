using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public class SingleValueOptimizedList<TValue> : ListBase<TValue> where TValue : class
{
	private object _singleOrList;

	public override int Count
	{
		get
		{
			if (_singleOrList == null)
			{
				return 0;
			}
			if (_singleOrList is TValue)
			{
				return 1;
			}
			List<TValue> list = (List<TValue>)_singleOrList;
			return list.Count;
		}
	}

	public override bool IsReadOnly => false;

	public override TValue this[int index]
	{
		get
		{
			if (_singleOrList == null)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (_singleOrList is TValue result)
			{
				if (index != 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return result;
			}
			List<TValue> list = (List<TValue>)_singleOrList;
			return list[index];
		}
		set
		{
			if (_singleOrList == null)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (_singleOrList is TValue)
			{
				if (index != 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				_singleOrList = value;
			}
			List<TValue> list = (List<TValue>)_singleOrList;
			list[index] = value;
		}
	}

	public override IEnumerator<TValue> GetEnumerator()
	{
		if (_singleOrList is TValue single)
		{
			yield return single;
		}
		else
		{
			if (_singleOrList == null)
			{
				yield break;
			}
			List<TValue> list = (List<TValue>)_singleOrList;
			foreach (TValue item in list)
			{
				yield return item;
			}
		}
	}

	public override void Add(TValue item)
	{
		if (_singleOrList == null)
		{
			_singleOrList = item;
		}
		else if (_singleOrList is TValue item2)
		{
			List<TValue> list = new List<TValue>();
			list.Add(item2);
			list.Add(item);
			List<TValue> singleOrList = list;
			_singleOrList = singleOrList;
		}
		else
		{
			List<TValue> list2 = (List<TValue>)_singleOrList;
			list2.Add(item);
		}
	}

	public override void Clear()
	{
		_singleOrList = null;
	}

	public override bool Remove(TValue item)
	{
		if (_singleOrList == null)
		{
			return false;
		}
		if (_singleOrList is TValue x)
		{
			if (EqualityComparer<TValue>.Default.Equals(x, item))
			{
				_singleOrList = null;
				return true;
			}
			return false;
		}
		List<TValue> list = (List<TValue>)_singleOrList;
		return list.Remove(item);
	}

	public override void Insert(int index, TValue item)
	{
		throw new NotImplementedException();
	}

	public override void RemoveAt(int index)
	{
		if (_singleOrList == null)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (_singleOrList is TValue)
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			_singleOrList = null;
		}
		else
		{
			List<TValue> list = (List<TValue>)_singleOrList;
			list.RemoveAt(index);
		}
	}
}

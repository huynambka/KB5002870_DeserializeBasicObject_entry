using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Collections;

public class TupleLookupTable<TItem1, TItem2> : IEnumerable<ValueTuple<TItem1, TItem2>>, IEnumerable
{
	private readonly List<ValueTuple<TItem1, TItem2>> _tuples = new List<ValueTuple<TItem1, TItem2>>();

	public IEnumerator<ValueTuple<TItem1, TItem2>> GetEnumerator()
	{
		return _tuples.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(TItem1 item1, TItem2 item2)
	{
		if (_tuples.Any((ValueTuple<TItem1, TItem2> tuple) => EqualityComparer<TItem1>.Default.Equals(tuple.Item1, item1) || EqualityComparer<TItem2>.Default.Equals(tuple.Item2, item2)))
		{
			throw new ArgumentException("Item(s) already exist in table");
		}
		_tuples.Add(new ValueTuple<TItem1, TItem2>(item1, item2));
	}

	public void Add(ValueTuple<TItem1, TItem2> tuple)
	{
		Add(tuple.Item1, tuple.Item2);
	}

	public bool LookupByItem1(TItem1 item1, out TItem2 item2)
	{
		ValueTuple<TItem1, TItem2> valueTuple = _tuples.Find((ValueTuple<TItem1, TItem2> t) => EqualityComparer<TItem1>.Default.Equals(item1, t.Item1));
		if (valueTuple != default(ValueTuple<TItem1, TItem2>))
		{
			item2 = valueTuple.Item2;
			return true;
		}
		item2 = default(TItem2);
		return false;
	}

	public bool LookupByItem2(TItem2 item2, out TItem1 item1)
	{
		ValueTuple<TItem1, TItem2> valueTuple = _tuples.Find((ValueTuple<TItem1, TItem2> t) => EqualityComparer<TItem2>.Default.Equals(item2, t.Item2));
		if (valueTuple != default(ValueTuple<TItem1, TItem2>))
		{
			item1 = valueTuple.Item1;
			return true;
		}
		item1 = default(TItem1);
		return false;
	}
}

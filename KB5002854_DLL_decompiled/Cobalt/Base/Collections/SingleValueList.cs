using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public class SingleValueList<TValue> : ListBase<TValue> where TValue : class
{
	private readonly Func<TValue> _getValue;

	public override int Count
	{
		get
		{
			if (_getValue() == null)
			{
				return 0;
			}
			return 1;
		}
	}

	public override TValue this[int index]
	{
		get
		{
			TValue val = _getValue();
			if (val != null && index != 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return _getValue();
		}
		set
		{
			throw new NotSupportedException("Readonly list");
		}
	}

	public SingleValueList(Func<TValue> getValue)
	{
		_getValue = getValue;
	}

	public override IEnumerator<TValue> GetEnumerator()
	{
		TValue value = _getValue();
		if (value != null)
		{
			yield return _getValue();
		}
	}
}

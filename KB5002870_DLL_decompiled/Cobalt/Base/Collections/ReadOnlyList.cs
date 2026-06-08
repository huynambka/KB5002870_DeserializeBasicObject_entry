using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

internal sealed class ReadOnlyList<TSource> : ListBase<TSource>
{
	private readonly IList<TSource> _list;

	public override int Count => _list.Count;

	public override TSource this[int index]
	{
		get
		{
			return _list[index];
		}
		set
		{
			throw new NotSupportedException("Collection is R/O");
		}
	}

	public ReadOnlyList(IList<TSource> list)
	{
		_list = list;
	}

	public override IEnumerator<TSource> GetEnumerator()
	{
		return _list.GetEnumerator();
	}
}

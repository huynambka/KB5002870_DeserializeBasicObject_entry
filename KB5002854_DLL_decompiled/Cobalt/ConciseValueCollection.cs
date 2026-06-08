using System;
using System.Collections;
using System.Collections.Generic;

namespace Cobalt;

public class ConciseValueCollection : IEnumerable<ConciseValue>, IEnumerable
{
	private readonly List<ConciseValue> _list;

	private readonly HashSet<string> _names;

	public ConciseValueCollection()
	{
		_list = new List<ConciseValue>();
		_names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
	}

	public void Add(ConciseValue conciseValue)
	{
		if (!_names.Contains(conciseValue.Name))
		{
			_list.Add(conciseValue);
			_names.Add(conciseValue.Name);
		}
	}

	public override string ToString()
	{
		return string.Join("", _list);
	}

	public IEnumerator<ConciseValue> GetEnumerator()
	{
		return _list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}

using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Collections;

public class EnumerableWithFastContains<T> : IEnumerable<T>, IEnumerable
{
	private readonly IEnumerable<T> _enumeration;

	private readonly HashSet<T> _set;

	public EnumerableWithFastContains(IEnumerable<T> enumerable)
	{
		if (enumerable is ICollection<T>)
		{
			_enumeration = enumerable;
		}
		else
		{
			_enumeration = new List<T>(enumerable);
		}
		_set = new HashSet<T>(_enumeration);
		_enumeration = enumerable;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _enumeration.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public bool Contains(T t)
	{
		if (_set != null)
		{
			return _set.Contains(t);
		}
		return _enumeration.Contains(t);
	}
}

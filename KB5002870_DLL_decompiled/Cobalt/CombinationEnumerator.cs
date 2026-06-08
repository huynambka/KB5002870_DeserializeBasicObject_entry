using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt;

public class CombinationEnumerator<T> : IEnumerator<IEnumerable<T>>, IDisposable, IEnumerator
{
	private bool _movedPastFirst;

	private readonly IEnumerable<IList<T>> _input;

	public IEnumerable<T> Current
	{
		get
		{
			foreach (IList<T> list in _input)
			{
				T firstElement = list.FirstOrDefault();
				if (firstElement != null)
				{
					yield return firstElement;
				}
			}
		}
	}

	object IEnumerator.Current => Current;

	public static CombinationEnumerator<T> Create(IEnumerable<IList<T>> input)
	{
		return new CombinationEnumerator<T>(input);
	}

	private CombinationEnumerator(IEnumerable<IList<T>> input)
	{
		_input = input;
	}

	public void Dispose()
	{
	}

	public bool MoveNext()
	{
		if (_movedPastFirst)
		{
			return false;
		}
		_movedPastFirst = true;
		return true;
	}

	public void Reset()
	{
		_movedPastFirst = false;
	}
}

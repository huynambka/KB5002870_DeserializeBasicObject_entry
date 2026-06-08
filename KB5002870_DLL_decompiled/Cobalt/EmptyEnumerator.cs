using System;
using System.Collections;
using System.Collections.Generic;

namespace Cobalt;

public class EmptyEnumerator<T> : IEnumerator<T>, IDisposable, IEnumerator
{
	public static readonly EmptyEnumerator<T> Instance = new EmptyEnumerator<T>();

	public T Current
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	object IEnumerator.Current
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	public void Dispose()
	{
	}

	public bool MoveNext()
	{
		return false;
	}

	public void Reset()
	{
	}
}

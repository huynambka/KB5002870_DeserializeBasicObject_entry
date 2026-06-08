using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Query;

internal class TestableEnumerator<T> : IEnumerator<T>, IDisposable, IEnumerator where T : class
{
	private IEnumerator<T> m_enumerator;

	private bool m_isFinished;

	public T Current
	{
		get
		{
			if (m_isFinished)
			{
				return null;
			}
			return m_enumerator.Current;
		}
	}

	public bool IsFinished => m_isFinished;

	object IEnumerator.Current => Current;

	public TestableEnumerator(IEnumerator<T> enumerator)
	{
		m_enumerator = enumerator;
	}

	public bool MoveNext()
	{
		if (m_isFinished)
		{
			return false;
		}
		m_isFinished = !m_enumerator.MoveNext();
		if (m_isFinished)
		{
			DisposeEnumerator();
		}
		return !m_isFinished;
	}

	public void Reset()
	{
		throw new NotSupportedException();
	}

	public void Dispose()
	{
		if (m_enumerator != null)
		{
			DisposeEnumerator();
		}
	}

	private void DisposeEnumerator()
	{
		m_enumerator.Dispose();
		m_enumerator = null;
	}
}

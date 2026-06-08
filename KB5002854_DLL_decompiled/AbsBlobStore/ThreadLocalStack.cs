using System;
using System.Collections.Generic;
using System.Threading;

namespace AbsBlobStore;

public abstract class ThreadLocalStack<T> : IDisposable
{
	private bool _pushed;

	private bool _disposed;

	private ThreadLocalStack<T> _previous;

	private static readonly ThreadLocal<ThreadLocalStack<T>> ThreadCurrent = new ThreadLocal<ThreadLocalStack<T>>();

	protected static ThreadLocalStack<T> CurrentInstance
	{
		get
		{
			if (ThreadCurrent.IsValueCreated)
			{
				return ThreadCurrent.Value;
			}
			return null;
		}
	}

	protected ThreadLocalStack<T> Previous => _previous;

	protected IEnumerable<ThreadLocalStack<T>> Stack
	{
		get
		{
			for (ThreadLocalStack<T> stackEntry = _previous; stackEntry != null; stackEntry = stackEntry._previous)
			{
				yield return stackEntry;
			}
		}
	}

	protected ThreadLocalStack()
	{
		Push();
	}

	private void Push()
	{
		if (_pushed)
		{
			throw new InvalidOperationException("Already pushed");
		}
		_previous = (ThreadCurrent.IsValueCreated ? ThreadCurrent.Value : null);
		ThreadCurrent.Value = this;
		_pushed = true;
	}

	private void Pop()
	{
		if (_pushed)
		{
			if (ThreadCurrent.Value != this)
			{
				throw new InvalidOperationException("Nesting failure of ThreadLocalStack");
			}
			OnPop();
			ThreadCurrent.Value = _previous;
			_previous = null;
			_pushed = false;
		}
	}

	protected virtual void OnPop()
	{
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			Pop();
			_disposed = true;
		}
	}
}

using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using Validation;

namespace System.Collections.Immutable;

public static class ImmutableQueue
{
	public static ImmutableQueue<T> Create<T>()
	{
		return ImmutableQueue<T>.Empty;
	}

	public static ImmutableQueue<T> Create<T>(T item)
	{
		return ImmutableQueue<T>.Empty.Enqueue(item);
	}

	public static ImmutableQueue<T> CreateRange<T>(IEnumerable<T> items)
	{
		Requires.NotNull(items, "items");
		ImmutableQueue<T> immutableQueue = ImmutableQueue<T>.Empty;
		foreach (T item in items)
		{
			immutableQueue = immutableQueue.Enqueue(item);
		}
		return immutableQueue;
	}

	public static ImmutableQueue<T> Create<T>(params T[] items)
	{
		Requires.NotNull(items, "items");
		ImmutableQueue<T> immutableQueue = ImmutableQueue<T>.Empty;
		foreach (T value in items)
		{
			immutableQueue = immutableQueue.Enqueue(value);
		}
		return immutableQueue;
	}

	public static IImmutableQueue<T> Dequeue<T>(this IImmutableQueue<T> queue, out T value)
	{
		Requires.NotNull(queue, "queue");
		value = queue.Peek();
		return queue.Dequeue();
	}
}
[DebuggerDisplay("IsEmpty = {IsEmpty}")]
[DebuggerTypeProxy(typeof(ImmutableQueueDebuggerProxy<>))]
public sealed class ImmutableQueue<T> : IImmutableQueue<T>, IEnumerable<T>, IEnumerable
{
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public struct Enumerator
	{
		private readonly ImmutableQueue<T> _originalQueue;

		private ImmutableStack<T> _remainingForwardsStack;

		private ImmutableStack<T> _remainingBackwardsStack;

		public T Current
		{
			get
			{
				if (_remainingForwardsStack == null)
				{
					throw new InvalidOperationException();
				}
				if (!_remainingForwardsStack.IsEmpty)
				{
					return _remainingForwardsStack.Peek();
				}
				if (!_remainingBackwardsStack.IsEmpty)
				{
					return _remainingBackwardsStack.Peek();
				}
				throw new InvalidOperationException();
			}
		}

		internal Enumerator(ImmutableQueue<T> queue)
		{
			_originalQueue = queue;
			_remainingForwardsStack = null;
			_remainingBackwardsStack = null;
		}

		public bool MoveNext()
		{
			if (_remainingForwardsStack == null)
			{
				_remainingForwardsStack = _originalQueue._forwards;
				_remainingBackwardsStack = _originalQueue.BackwardsReversed;
			}
			else if (!_remainingForwardsStack.IsEmpty)
			{
				_remainingForwardsStack = _remainingForwardsStack.Pop();
			}
			else if (!_remainingBackwardsStack.IsEmpty)
			{
				_remainingBackwardsStack = _remainingBackwardsStack.Pop();
			}
			if (_remainingForwardsStack.IsEmpty)
			{
				return !_remainingBackwardsStack.IsEmpty;
			}
			return true;
		}
	}

	private class EnumeratorObject : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly ImmutableQueue<T> _originalQueue;

		private ImmutableStack<T> _remainingForwardsStack;

		private ImmutableStack<T> _remainingBackwardsStack;

		private bool _disposed;

		public T Current
		{
			get
			{
				ThrowIfDisposed();
				if (_remainingForwardsStack == null)
				{
					throw new InvalidOperationException();
				}
				if (!_remainingForwardsStack.IsEmpty)
				{
					return _remainingForwardsStack.Peek();
				}
				if (!_remainingBackwardsStack.IsEmpty)
				{
					return _remainingBackwardsStack.Peek();
				}
				throw new InvalidOperationException();
			}
		}

		object IEnumerator.Current => Current;

		internal EnumeratorObject(ImmutableQueue<T> queue)
		{
			_originalQueue = queue;
		}

		public bool MoveNext()
		{
			ThrowIfDisposed();
			if (_remainingForwardsStack == null)
			{
				_remainingForwardsStack = _originalQueue._forwards;
				_remainingBackwardsStack = _originalQueue.BackwardsReversed;
			}
			else if (!_remainingForwardsStack.IsEmpty)
			{
				_remainingForwardsStack = _remainingForwardsStack.Pop();
			}
			else if (!_remainingBackwardsStack.IsEmpty)
			{
				_remainingBackwardsStack = _remainingBackwardsStack.Pop();
			}
			if (_remainingForwardsStack.IsEmpty)
			{
				return !_remainingBackwardsStack.IsEmpty;
			}
			return true;
		}

		public void Reset()
		{
			ThrowIfDisposed();
			_remainingBackwardsStack = null;
			_remainingForwardsStack = null;
		}

		public void Dispose()
		{
			_disposed = true;
		}

		private void ThrowIfDisposed()
		{
			if (_disposed)
			{
				Requires.FailObjectDisposed(this);
			}
		}
	}

	private static readonly ImmutableQueue<T> s_EmptyField = new ImmutableQueue<T>(ImmutableStack<T>.Empty, ImmutableStack<T>.Empty);

	private readonly ImmutableStack<T> _backwards;

	private readonly ImmutableStack<T> _forwards;

	private ImmutableStack<T> _backwardsReversed;

	public bool IsEmpty
	{
		get
		{
			if (_forwards.IsEmpty)
			{
				return _backwards.IsEmpty;
			}
			return false;
		}
	}

	public static ImmutableQueue<T> Empty => s_EmptyField;

	private ImmutableStack<T> BackwardsReversed
	{
		get
		{
			if (_backwardsReversed == null)
			{
				_backwardsReversed = _backwards.Reverse();
			}
			return _backwardsReversed;
		}
	}

	private ImmutableQueue(ImmutableStack<T> forward, ImmutableStack<T> backward)
	{
		Requires.NotNull(forward, "forward");
		Requires.NotNull(backward, "backward");
		_forwards = forward;
		_backwards = backward;
		_backwardsReversed = null;
	}

	public ImmutableQueue<T> Clear()
	{
		return Empty;
	}

	IImmutableQueue<T> IImmutableQueue<T>.Clear()
	{
		return Clear();
	}

	public T Peek()
	{
		if (IsEmpty)
		{
			throw new InvalidOperationException(System.SR.InvalidEmptyOperation);
		}
		return _forwards.Peek();
	}

	public ImmutableQueue<T> Enqueue(T value)
	{
		if (IsEmpty)
		{
			return new ImmutableQueue<T>(ImmutableStack<T>.Empty.Push(value), ImmutableStack<T>.Empty);
		}
		return new ImmutableQueue<T>(_forwards, _backwards.Push(value));
	}

	IImmutableQueue<T> IImmutableQueue<T>.Enqueue(T value)
	{
		return Enqueue(value);
	}

	public ImmutableQueue<T> Dequeue()
	{
		if (IsEmpty)
		{
			throw new InvalidOperationException(System.SR.InvalidEmptyOperation);
		}
		ImmutableStack<T> immutableStack = _forwards.Pop();
		if (!immutableStack.IsEmpty)
		{
			return new ImmutableQueue<T>(immutableStack, _backwards);
		}
		if (_backwards.IsEmpty)
		{
			return Empty;
		}
		return new ImmutableQueue<T>(BackwardsReversed, ImmutableStack<T>.Empty);
	}

	public ImmutableQueue<T> Dequeue(out T value)
	{
		value = Peek();
		return Dequeue();
	}

	IImmutableQueue<T> IImmutableQueue<T>.Dequeue()
	{
		return Dequeue();
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return new EnumeratorObject(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new EnumeratorObject(this);
	}
}

using System;

namespace Cobalt.Base.Collections;

public abstract class StackItem<T> : IDisposable where T : StackItem<T>
{
	private bool _disposed;

	private readonly StackItem<T> _previous;

	public ItemManagedStack<T> Stack { get; private set; }

	public T Previous => (T)_previous;

	protected StackItem(ItemManagedStack<T> stack)
	{
		Stack = stack;
		_previous = stack.Push(this);
	}

	public abstract StackItem<T> Clone(ItemManagedStack<T> stack);

	private void Pop()
	{
		if (Stack != null)
		{
			OnBeforePop();
			Stack.Pop(this, _previous);
			Stack = null;
		}
	}

	protected virtual void OnBeforePop()
	{
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && !_disposed)
		{
			Pop();
			_disposed = true;
		}
	}
}

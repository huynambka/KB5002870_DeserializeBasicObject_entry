using System;

namespace Microsoft.Office.Audit.Common;

public abstract class DisposableBase : IDisposableImpl, IDisposable
{
	private class DisposeTracker : IDisposable
	{
		public DisposeTracker()
		{
			ActiveCount++;
		}

		public void Dispose()
		{
			ActiveCount--;
		}
	}

	private DisposableImpl<DisposableBase> disposableImpl;

	private IDisposable disposeTracker;

	public static Func<IDisposable> DefualtDisposeTrackerFactory { get; set; }

	public bool IsDisposed => disposableImpl.IsDisposed;

	public bool IsDisposing => disposableImpl.IsDisposing;

	internal static int ActiveCount { get; private set; }

	protected DisposableBase()
	{
		disposableImpl = new DisposableImpl<DisposableBase>(this);
	}

	~DisposableBase()
	{
		disposableImpl.FinalizeImpl(this);
	}

	public void Dispose()
	{
		disposableImpl.DisposeImpl(this);
	}

	IDisposable IDisposableImpl.InternalGetDisposeTracker()
	{
		return InternalGetDisposeTracker();
	}

	void IDisposableImpl.InternalDispose(bool calledFromDispose)
	{
		InternalDispose(calledFromDispose);
	}

	protected void CheckDisposed()
	{
		disposableImpl.CheckDisposed(this);
	}

	protected virtual IDisposable InternalGetDisposeTracker()
	{
		IDisposable disposable = disposeTracker;
		if (disposable == null)
		{
			IDisposable obj = ((DefualtDisposeTrackerFactory != null) ? DefualtDisposeTrackerFactory() : null) ?? new DisposeTracker();
			IDisposable disposable2 = obj;
			disposeTracker = obj;
			disposable = disposable2;
		}
		return disposable;
	}

	protected abstract void InternalDispose(bool calledFromDispose);
}

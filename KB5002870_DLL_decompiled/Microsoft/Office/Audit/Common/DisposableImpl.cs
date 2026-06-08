using System;
using System.Threading;

namespace Microsoft.Office.Audit.Common;

public struct DisposableImpl<T> where T : class, IDisposableImpl
{
	private class FakeFlag : IDisposable
	{
		public void Dispose()
		{
		}
	}

	private static readonly IDisposable Disposing = new FakeFlag();

	private static readonly IDisposable Disposed = new FakeFlag();

	private IDisposable disposeTracker;

	public bool IsDisposed => object.ReferenceEquals(disposeTracker, Disposed);

	public bool IsDisposing => object.ReferenceEquals(disposeTracker, Disposing);

	public DisposableImpl(T disposable)
	{
		disposeTracker = disposable.InternalGetDisposeTracker();
	}

	public void DisposeImpl(T disposable)
	{
		Dispose(disposable, calledFromDispose: true);
		GC.SuppressFinalize(disposable);
	}

	public void FinalizeImpl(T disposable)
	{
		Dispose(disposable, calledFromDispose: false);
	}

	public void CheckDisposed(T disposable)
	{
		if (object.ReferenceEquals(disposeTracker, Disposed))
		{
			throw new ObjectDisposedException(disposable.GetType().ToString());
		}
	}

	private void Dispose(T disposable, bool calledFromDispose)
	{
		IDisposable disposable2 = Interlocked.Exchange(ref disposeTracker, Disposing);
		if (object.ReferenceEquals(disposable2, Disposing))
		{
			return;
		}
		try
		{
			if (!object.ReferenceEquals(disposable2, Disposed))
			{
				if (calledFromDispose && disposable2 != null)
				{
					disposable2.Dispose();
					disposable2 = null;
				}
				disposable.InternalDispose(calledFromDispose);
				disposable2 = Disposed;
			}
		}
		finally
		{
			Interlocked.Exchange(ref disposeTracker, disposable2);
		}
	}
}

using System;
using System.Threading;

namespace Microsoft.AnalysisServices.Streaming.Internal;

internal sealed class TrackedObjectReference<T> : IDisposable, ICloneable where T : class, IDisposable
{
	private int disposedIfNonZero;

	private Action onDispose;

	private Action onClone;

	private T value;

	public T Value
	{
		get
		{
			if (Disposed)
			{
				throw new ObjectDisposedException("this");
			}
			T result = value;
			if (Disposed)
			{
				throw new ObjectDisposedException("this");
			}
			return result;
		}
	}

	private bool Disposed => Thread.VolatileRead(ref disposedIfNonZero) != 0;

	public TrackedObjectReference(T value, Action onDispose, Action onClone)
	{
		disposedIfNonZero = 0;
		this.value = value;
		this.onDispose = onDispose;
		this.onClone = onClone;
	}

	public TrackedObjectReference<T> Clone()
	{
		if (Disposed)
		{
			throw new ObjectDisposedException("this");
		}
		onClone();
		return new TrackedObjectReference<T>(value, onDispose, onClone);
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	void IDisposable.Dispose()
	{
		if (Interlocked.Exchange(ref disposedIfNonZero, 1) == 0)
		{
			onDispose();
		}
	}

	public void Release()
	{
		((IDisposable)this).Dispose();
	}
}

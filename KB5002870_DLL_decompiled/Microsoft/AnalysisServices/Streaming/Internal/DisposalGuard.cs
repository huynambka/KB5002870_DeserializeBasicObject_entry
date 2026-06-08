using System;
using System.Threading;

namespace Microsoft.AnalysisServices.Streaming.Internal;

internal sealed class DisposalGuard : IDisposable
{
	private class GuardToken : IDisposable
	{
		private CountdownEvent canDispose;

		public GuardToken(CountdownEvent canDispose)
		{
			this.canDispose = canDispose;
		}

		public void Dispose()
		{
			if (canDispose != null)
			{
				canDispose.Signal();
				canDispose = null;
			}
		}
	}

	private CountdownEvent canDispose;

	private readonly Action onDispose;

	internal bool CanDispose => canDispose.IsSet;

	public bool IsDisposed => Interlocked.CompareExchange(ref canDispose, null, null) == null;

	public DisposalGuard(Action onDispose)
	{
		canDispose = new CountdownEvent(1);
		this.onDispose = onDispose;
	}

	public IDisposable AcquireGuard()
	{
		if (IsDisposed)
		{
			return null;
		}
		CountdownEvent countdownEvent = Interlocked.CompareExchange(ref canDispose, null, null);
		bool flag;
		try
		{
			flag = countdownEvent.TryAddCount();
		}
		catch (ObjectDisposedException)
		{
			flag = false;
		}
		if (!flag)
		{
			return null;
		}
		if (IsDisposed)
		{
			countdownEvent.Signal();
			return null;
		}
		return new GuardToken(countdownEvent);
	}

	public IDisposable EnsureNoDispose()
	{
		return EnsureNoDispose(null);
	}

	public IDisposable EnsureNoDispose(CancellationToken? ctx)
	{
		if (ctx.HasValue)
		{
			ctx.Value.ThrowIfCancellationRequested();
		}
		if (IsDisposed)
		{
			throw new ObjectDisposedException(null);
		}
		IDisposable disposable = AcquireGuard();
		if (IsDisposed)
		{
			if (disposable != null)
			{
				disposable.Dispose();
				disposable = null;
			}
			if (ctx.HasValue)
			{
				ctx.Value.ThrowIfCancellationRequested();
			}
			throw new ObjectDisposedException(null);
		}
		return disposable;
	}

	public void Dispose()
	{
		CountdownEvent countdownEvent = Interlocked.Exchange(ref canDispose, null);
		if (countdownEvent != null)
		{
			countdownEvent.Signal();
			countdownEvent.Wait();
			countdownEvent.Dispose();
			if (onDispose != null)
			{
				onDispose();
			}
		}
	}
}

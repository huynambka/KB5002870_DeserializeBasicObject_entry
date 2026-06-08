using System;
using System.Threading;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb.IntegratedPipeline;

internal class StageAsyncResult : IAsyncResult
{
	private readonly AsyncCallback _callback;

	private readonly Action _completing;

	private volatile int _managedThreadId;

	private int _completions;

	private ErrorState _error;

	public WaitHandle AsyncWaitHandle
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public bool IsCompleted { get; private set; }

	public object AsyncState { get; private set; }

	public bool CompletedSynchronously { get; private set; }

	public StageAsyncResult(AsyncCallback callback, object extradata, Action completing)
	{
		_managedThreadId = Thread.CurrentThread.ManagedThreadId;
		_callback = callback;
		AsyncState = extradata;
		_completing = completing;
	}

	public void InitialThreadReturning()
	{
		_managedThreadId = int.MinValue;
	}

	public void Fail(ErrorState error)
	{
		_error = error;
		TryComplete();
	}

	public void TryComplete()
	{
		if (Interlocked.Increment(ref _completions) == 1)
		{
			if (_managedThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				CompletedSynchronously = true;
			}
			IsCompleted = true;
			_completing();
			if (_callback != null)
			{
				_callback(this);
			}
		}
	}

	public static void End(IAsyncResult ar)
	{
		StageAsyncResult stageAsyncResult = (StageAsyncResult)ar;
		if (!stageAsyncResult.IsCompleted)
		{
			throw new NotImplementedException();
		}
		if (stageAsyncResult._error != null)
		{
			stageAsyncResult._error.Rethrow();
		}
	}
}

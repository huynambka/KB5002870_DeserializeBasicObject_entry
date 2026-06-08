using System;
using System.Threading;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb;

internal class CallContextAsyncResult : IAsyncResult
{
	private const string TraceName = "Microsoft.Owin.Host.SystemWeb.CallContextAsyncResult";

	private static readonly AsyncCallback NoopAsyncCallback = delegate
	{
	};

	private static readonly AsyncCallback SecondAsyncCallback = delegate
	{
	};

	private static readonly ITrace Trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.CallContextAsyncResult");

	private readonly IDisposable _cleanup;

	private AsyncCallback _callback;

	private volatile bool _isCompleted;

	private ErrorState _errorState;

	public bool IsCompleted => _isCompleted;

	public WaitHandle AsyncWaitHandle => null;

	public object AsyncState { get; private set; }

	public bool CompletedSynchronously { get; private set; }

	internal CallContextAsyncResult(IDisposable cleanup, AsyncCallback callback, object extraData)
	{
		_cleanup = cleanup;
		_callback = callback ?? NoopAsyncCallback;
		AsyncState = extraData;
	}

	public void Complete(bool completedSynchronously, ErrorState errorState)
	{
		_errorState = errorState;
		CompletedSynchronously = completedSynchronously;
		_isCompleted = true;
		try
		{
			Interlocked.Exchange(ref _callback, SecondAsyncCallback)(this);
		}
		catch (Exception error)
		{
			Trace.WriteError(Resources.Trace_OwinCallContextCallbackException, error);
		}
	}

	public static void End(IAsyncResult result)
	{
		if (!(result is CallContextAsyncResult callContextAsyncResult))
		{
			throw new ArgumentException(string.Empty, "result");
		}
		if (callContextAsyncResult._cleanup != null)
		{
			callContextAsyncResult._cleanup.Dispose();
		}
		if (callContextAsyncResult._errorState != null)
		{
			callContextAsyncResult._errorState.Rethrow();
		}
		if (!callContextAsyncResult.IsCompleted)
		{
			throw new ArgumentException(string.Empty, "result");
		}
	}
}

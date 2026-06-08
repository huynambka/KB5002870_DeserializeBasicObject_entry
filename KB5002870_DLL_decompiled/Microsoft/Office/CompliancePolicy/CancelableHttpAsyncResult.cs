using System;
using System.Threading;

namespace Microsoft.Office.CompliancePolicy;

internal sealed class CancelableHttpAsyncResult : ICancelableAsyncResult, IAsyncResult
{
	private object syncRoot = new object();

	private object asyncState;

	private HttpClient httpClient;

	private ManualResetEvent asyncWaitHandle;

	private bool isCompleted;

	private AsyncCallback completionCallback;

	private Exception exception;

	private bool endCalled;

	public object AsyncState => asyncState;

	public WaitHandle AsyncWaitHandle
	{
		get
		{
			lock (syncRoot)
			{
				if (asyncWaitHandle == null)
				{
					asyncWaitHandle = new ManualResetEvent(initialState: false);
					if (isCompleted)
					{
						asyncWaitHandle.Set();
					}
				}
			}
			return asyncWaitHandle;
		}
	}

	public bool IsCompleted => isCompleted;

	public bool IsCanceled => exception is DownloadCanceledException;

	public bool CompletedSynchronously => httpClient.CompletedSynchronously;

	public Exception Exception
	{
		get
		{
			return exception;
		}
		internal set
		{
			exception = value;
		}
	}

	internal HttpClient HttpClient => httpClient;

	internal bool EndCalled
	{
		get
		{
			return endCalled;
		}
		set
		{
			endCalled = value;
		}
	}

	internal CancelableHttpAsyncResult(AsyncCallback completionCallback, object state, HttpClient httpClient)
	{
		if (httpClient == null)
		{
			throw new ArgumentNullException("httpClient");
		}
		asyncState = state;
		this.httpClient = httpClient;
		this.completionCallback = completionCallback;
	}

	public void Cancel()
	{
		bool flag = false;
		Exception e = new DownloadCanceledException();
		lock (syncRoot)
		{
			if (isCompleted)
			{
				return;
			}
			flag = httpClient.TryClose(HttpClient.GetDisconnectReason(e));
		}
		if (flag)
		{
			InvokeCompleted(e);
		}
	}

	internal void InvokeCompleted()
	{
		lock (syncRoot)
		{
			if (isCompleted)
			{
				throw new InvalidOperationException("Operation already completed");
			}
			isCompleted = true;
			if (asyncWaitHandle != null)
			{
				asyncWaitHandle.Set();
			}
		}
		if (completionCallback != null)
		{
			completionCallback(this);
		}
	}

	internal void InvokeCompleted(Exception e)
	{
		exception = e;
		InvokeCompleted();
	}
}

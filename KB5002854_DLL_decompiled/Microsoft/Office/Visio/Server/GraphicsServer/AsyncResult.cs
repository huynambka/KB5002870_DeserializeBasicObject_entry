using System;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class AsyncResult : IAsyncResult, IDisposable
{
	private AsyncCallback callback;

	private object state;

	private ManualResetEvent manualResentEvent;

	private SPServiceContext serviceContext;

	private CultureInfo currentCulture;

	private CultureInfo uiculture;

	private Guid correlationId;

	private Exception exception;

	object IAsyncResult.AsyncState => state;

	public ManualResetEvent AsyncWait => manualResentEvent;

	WaitHandle IAsyncResult.AsyncWaitHandle => AsyncWait;

	bool IAsyncResult.CompletedSynchronously => false;

	bool IAsyncResult.IsCompleted => manualResentEvent.WaitOne(0, exitContext: false);

	internal SPServiceContext SharePointServiceContext => serviceContext;

	internal CultureInfo CurrentCulture => currentCulture;

	internal CultureInfo UICulture => uiculture;

	internal Guid UlsCorrelationId => correlationId;

	internal Exception HandledException
	{
		get
		{
			return exception;
		}
		set
		{
			exception = value;
		}
	}

	internal AsyncResult(AsyncCallback callback, object state)
	{
		this.callback = callback;
		this.state = state;
		manualResentEvent = new ManualResetEvent(initialState: false);
		serviceContext = SPServiceContext.Current;
		currentCulture = Thread.CurrentThread.CurrentCulture;
		uiculture = Thread.CurrentThread.CurrentUICulture;
		correlationId = ULS.CorrelationGetVisibleID();
	}

	void IDisposable.Dispose()
	{
		manualResentEvent.Close();
		manualResentEvent = null;
		state = null;
		callback = null;
	}

	internal void Complete()
	{
		manualResentEvent.Set();
		if (callback != null)
		{
			callback(this);
		}
	}
}

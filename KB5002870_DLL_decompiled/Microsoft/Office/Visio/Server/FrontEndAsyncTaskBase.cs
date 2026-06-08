using System;
using System.Threading;

namespace Microsoft.Office.Visio.Server;

internal abstract class FrontEndAsyncTaskBase : IAsyncResult
{
	private readonly AsyncCallback callback;

	private readonly object asyncState;

	private bool completed;

	public WaitHandle AsyncWaitHandle
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public object AsyncState => asyncState;

	public bool IsCompleted => completed;

	public bool CompletedSynchronously => false;

	public FrontEndAsyncTaskBase(AsyncCallback callback, object asyncState)
	{
		this.callback = callback;
		this.asyncState = asyncState;
	}

	public abstract void Start();

	protected void SetCompleted()
	{
		completed = true;
		callback(this);
	}
}

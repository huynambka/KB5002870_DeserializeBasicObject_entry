using System;
using System.Threading;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPTimerJobWaitHandle : EventWaitHandle
{
	private SPTimerJobAsyncResult m_AsyncResult;

	public SPTimerJobWaitHandle(SPTimerJobAsyncResult asyncResult)
		: base(initialState: false, EventResetMode.ManualReset)
	{
		if (asyncResult == null)
		{
			throw new ArgumentNullException("asyncResult");
		}
		m_AsyncResult = asyncResult;
	}

	public override bool WaitOne()
	{
		m_AsyncResult.AsyncWaitForCompletion();
		return base.WaitOne();
	}

	public override bool WaitOne(int millisecondsTimeout, bool exitContext)
	{
		m_AsyncResult.AsyncWaitForCompletion();
		return base.WaitOne(millisecondsTimeout, exitContext);
	}

	public override bool WaitOne(TimeSpan timeout, bool exitContext)
	{
		m_AsyncResult.AsyncWaitForCompletion();
		return base.WaitOne(timeout, exitContext);
	}
}

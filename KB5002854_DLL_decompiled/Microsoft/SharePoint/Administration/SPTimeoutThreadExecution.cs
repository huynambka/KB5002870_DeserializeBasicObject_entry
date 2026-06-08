using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPTimeoutThreadExecution
{
	private Thread executingThread;

	private int timeout;

	private SPTimeoutThreadExecution(int callerTimeoutMilliseconds)
	{
		timeout = callerTimeoutMilliseconds;
		executingThread = Thread.CurrentThread;
	}

	private void ThreadMonitor(Semaphore trigger)
	{
		try
		{
			if (!trigger.WaitOne(timeout))
			{
				executingThread.Abort();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5247321u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPTimeoutThreadExecution encountered an error while cancelling hanging thread.");
			ULS.SendExceptionTag(5247322u, ULSCat.msoulscat_WSS_General, ex);
		}
	}

	internal static bool Run(int callerTimeoutMilliseconds, Action callerMethod)
	{
		if (callerTimeoutMilliseconds <= 0)
		{
			callerMethod();
			return true;
		}
		SPTimeoutThreadExecution monitor = new SPTimeoutThreadExecution(callerTimeoutMilliseconds);
		Semaphore trigger = new Semaphore(0, 1);
		Thread thread = new Thread((ThreadStart)delegate
		{
			monitor.ThreadMonitor(trigger);
		});
		try
		{
			try
			{
				thread.Start();
				callerMethod();
				trigger.Release();
			}
			catch (Exception)
			{
				trigger.Release();
				throw;
			}
			return true;
		}
		catch (ThreadAbortException ex2)
		{
			ULS.SendTraceTag(5247323u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPTimeoutThreadExecution timed out after {0} milliseconds.  Cancelling operation.", callerTimeoutMilliseconds);
			ULS.SendExceptionTag(5247324u, ULSCat.msoulscat_WSS_General, ex2);
			Thread.ResetAbort();
			return false;
		}
	}
}

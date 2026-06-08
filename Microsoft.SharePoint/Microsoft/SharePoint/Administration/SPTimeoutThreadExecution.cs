using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A36 RID: 2614
	internal class SPTimeoutThreadExecution
	{
		// Token: 0x06006D25 RID: 27941 RVA: 0x003339DD File Offset: 0x00331BDD
		private SPTimeoutThreadExecution(int callerTimeoutMilliseconds)
		{
			this.timeout = callerTimeoutMilliseconds;
			this.executingThread = Thread.CurrentThread;
		}

		// Token: 0x06006D26 RID: 27942 RVA: 0x003339F8 File Offset: 0x00331BF8
		private void ThreadMonitor(Semaphore trigger)
		{
			try
			{
				if (!trigger.WaitOne(this.timeout))
				{
					this.executingThread.Abort();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5247321U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPTimeoutThreadExecution encountered an error while cancelling hanging thread.");
				ULS.SendExceptionTag(5247322U, ULSCat.msoulscat_WSS_General, ex);
			}
		}

		// Token: 0x06006D27 RID: 27943 RVA: 0x00333A78 File Offset: 0x00331C78
		internal static bool Run(int callerTimeoutMilliseconds, Action callerMethod)
		{
			if (callerTimeoutMilliseconds <= 0)
			{
				callerMethod();
				return true;
			}
			SPTimeoutThreadExecution monitor = new SPTimeoutThreadExecution(callerTimeoutMilliseconds);
			Semaphore trigger = new Semaphore(0, 1);
			Thread thread = new Thread(delegate
			{
				monitor.ThreadMonitor(trigger);
			});
			bool flag;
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
				flag = true;
			}
			catch (ThreadAbortException ex)
			{
				ULS.SendTraceTag(5247323U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPTimeoutThreadExecution timed out after {0} milliseconds.  Cancelling operation.", new object[] { callerTimeoutMilliseconds });
				ULS.SendExceptionTag(5247324U, ULSCat.msoulscat_WSS_General, ex);
				Thread.ResetAbort();
				flag = false;
			}
			return flag;
		}

		// Token: 0x04004018 RID: 16408
		private Thread executingThread;

		// Token: 0x04004019 RID: 16409
		private int timeout;
	}
}

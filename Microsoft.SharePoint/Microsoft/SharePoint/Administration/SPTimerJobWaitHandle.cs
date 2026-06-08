using System;
using System.Threading;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A2D RID: 2605
	internal sealed class SPTimerJobWaitHandle : EventWaitHandle
	{
		// Token: 0x06006CDF RID: 27871 RVA: 0x00330750 File Offset: 0x0032E950
		public SPTimerJobWaitHandle(SPTimerJobAsyncResult asyncResult)
			: base(false, EventResetMode.ManualReset)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			this.m_AsyncResult = asyncResult;
		}

		// Token: 0x06006CE0 RID: 27872 RVA: 0x0033076F File Offset: 0x0032E96F
		public override bool WaitOne()
		{
			this.m_AsyncResult.AsyncWaitForCompletion();
			return base.WaitOne();
		}

		// Token: 0x06006CE1 RID: 27873 RVA: 0x00330782 File Offset: 0x0032E982
		public override bool WaitOne(int millisecondsTimeout, bool exitContext)
		{
			this.m_AsyncResult.AsyncWaitForCompletion();
			return base.WaitOne(millisecondsTimeout, exitContext);
		}

		// Token: 0x06006CE2 RID: 27874 RVA: 0x00330797 File Offset: 0x0032E997
		public override bool WaitOne(TimeSpan timeout, bool exitContext)
		{
			this.m_AsyncResult.AsyncWaitForCompletion();
			return base.WaitOne(timeout, exitContext);
		}

		// Token: 0x04003FE4 RID: 16356
		private SPTimerJobAsyncResult m_AsyncResult;
	}
}

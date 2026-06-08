using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A29 RID: 2601
	internal sealed class SPTimerJobAsyncResult : IAsyncResult, IDisposable
	{
		// Token: 0x06006CCA RID: 27850 RVA: 0x0032F700 File Offset: 0x0032D900
		private SPTimerJobAsyncResult(SPJobDefinition jobDefinition, TimeSpan timeout, AsyncCallback callback, object state)
		{
			if (null == jobDefinition)
			{
				throw new ArgumentNullException("jobDefinition");
			}
			if (jobDefinition.IsRecurring)
			{
				throw new InvalidOperationException();
			}
			this.m_JobDefinitionId = jobDefinition.Id;
			this.m_EndWaitTimeUtc = DateTime.UtcNow.Add(timeout);
			this.m_IsCompleted = false;
			this.m_Callback = callback;
			this.m_State = state;
			this.m_WaitHandle = new SPTimerJobWaitHandle(this);
		}

		// Token: 0x06006CCB RID: 27851 RVA: 0x0032F790 File Offset: 0x0032D990
		public static SPTimerJobAsyncResult Create(SPJobDefinition jobDefinition, TimeSpan timeout, AsyncCallback callback, object state)
		{
			SPTimerJobAsyncResult sptimerJobAsyncResult = new SPTimerJobAsyncResult(jobDefinition, timeout, callback, state);
			ULS.SendTraceTag(1647932725U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SPTimerJobAsyncResult '{0}': Created SPTimerJobAsyncResult.", new object[] { jobDefinition.Id.ToString() });
			if (sptimerJobAsyncResult.m_Callback != null)
			{
				sptimerJobAsyncResult.AsyncWaitForCompletion();
			}
			return sptimerJobAsyncResult;
		}

		// Token: 0x06006CCC RID: 27852 RVA: 0x0032F7EC File Offset: 0x0032D9EC
		public void End()
		{
			ULS.SendTraceTag(1647932726U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SPTimerJobAsyncResult '{0}': SPTimerJobAsyncResult.End() invoked.", new object[] { this.m_JobDefinitionId.ToString() });
			if (!this.IsCompleted)
			{
				ULS.SendTraceTag(1647932727U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SPTimerJobAsyncResult '{0}': Timer job has not completed.  Blocking until job completes.", new object[] { this.m_JobDefinitionId.ToString() });
				if (!this.m_IsWaiting)
				{
					lock (this.m_SetupLock)
					{
						if (!this.m_IsWaiting)
						{
							this.WaitForCompletion(this.m_State);
						}
						else
						{
							TimeSpan timeSpan = this.CalculateTimeOut();
							this.AsyncWaitHandle.WaitOne(timeSpan, false);
						}
						goto IL_00D9;
					}
				}
				TimeSpan timeSpan2 = this.CalculateTimeOut();
				this.AsyncWaitHandle.WaitOne(timeSpan2, false);
			}
			IL_00D9:
			if (this.m_FirstLoggedException != null)
			{
				throw this.m_FirstLoggedException;
			}
		}

		// Token: 0x06006CCD RID: 27853 RVA: 0x0032F8F4 File Offset: 0x0032DAF4
		internal void AsyncWaitForCompletion()
		{
			if (!this.m_IsWaiting)
			{
				lock (this.m_SetupLock)
				{
					if (!this.m_IsWaiting)
					{
						ThreadPool.QueueUserWorkItem(new WaitCallback(this.WaitForCompletion));
						Thread.MemoryBarrier();
						this.m_IsWaiting = true;
						ULS.SendTraceTag(1647932728U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SPTimerJobAsyncResult '{0}': Background thread created.  Actively waiting for job completion.", new object[] { this.m_JobDefinitionId.ToString() });
					}
				}
			}
		}

		// Token: 0x06006CCE RID: 27854 RVA: 0x0032F990 File Offset: 0x0032DB90
		private void WaitForCompletion(object state)
		{
			try
			{
				SPJobDefinition spjobDefinition = SPFarm.LocalOrThrow.GetObject(this.m_JobDefinitionId) as SPJobDefinition;
				if (null != spjobDefinition)
				{
					TimeSpan timeSpan = this.CalculateTimeOut();
					spjobDefinition.WaitForCompletion(timeSpan);
				}
				this.ExecuteCallback();
				this.m_WaitHandle.Set();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1647932729U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SPTimerJobAsyncResult '{0}': An error occurred while waiting for completion: {1}", new object[]
				{
					this.m_JobDefinitionId.ToString(),
					ex.ToString()
				});
				if (this.m_FirstLoggedException == null)
				{
					this.m_FirstLoggedException = ex;
					this.m_WaitHandle.Set();
				}
			}
		}

		// Token: 0x06006CCF RID: 27855 RVA: 0x0032FA48 File Offset: 0x0032DC48
		private TimeSpan CalculateTimeOut()
		{
			TimeSpan timeSpan = this.m_EndWaitTimeUtc.Subtract(DateTime.UtcNow);
			if (timeSpan.CompareTo(TimeSpan.Zero) < 0)
			{
				timeSpan = TimeSpan.Zero;
			}
			return timeSpan;
		}

		// Token: 0x06006CD0 RID: 27856 RVA: 0x0032FA7C File Offset: 0x0032DC7C
		private void ExecuteCallback()
		{
			if (!this.m_CallbackExecuted)
			{
				lock (this.m_CallbackLock)
				{
					if (!this.m_CallbackExecuted)
					{
						if (this.m_Callback != null)
						{
							try
							{
								this.m_Callback(this);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1647932769U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SPTimerJobAsyncResult '{0}': Exception thrown while executing completion callback: {1}", new object[]
								{
									this.m_JobDefinitionId.ToString(),
									ex.ToString()
								});
							}
						}
						this.m_CallbackExecuted = true;
					}
				}
			}
		}

		// Token: 0x17001EDB RID: 7899
		// (get) Token: 0x06006CD1 RID: 27857 RVA: 0x0032FB30 File Offset: 0x0032DD30
		public object AsyncState
		{
			get
			{
				return this.m_State;
			}
		}

		// Token: 0x17001EDC RID: 7900
		// (get) Token: 0x06006CD2 RID: 27858 RVA: 0x0032FB38 File Offset: 0x0032DD38
		public bool CompletedSynchronously
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001EDD RID: 7901
		// (get) Token: 0x06006CD3 RID: 27859 RVA: 0x0032FB3B File Offset: 0x0032DD3B
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				return this.m_WaitHandle;
			}
		}

		// Token: 0x17001EDE RID: 7902
		// (get) Token: 0x06006CD4 RID: 27860 RVA: 0x0032FB43 File Offset: 0x0032DD43
		public bool IsCompleted
		{
			get
			{
				if (!this.m_IsCompleted && SPJobDefinition.JobHasCompleted(this.m_JobDefinitionId))
				{
					this.m_IsCompleted = true;
				}
				return this.m_IsCompleted;
			}
		}

		// Token: 0x06006CD5 RID: 27861 RVA: 0x0032FB67 File Offset: 0x0032DD67
		public void Dispose()
		{
			if (this.m_WaitHandle != null)
			{
				((IDisposable)this.m_WaitHandle).Dispose();
				this.m_WaitHandle = null;
			}
		}

		// Token: 0x04003FD8 RID: 16344
		private bool m_IsWaiting;

		// Token: 0x04003FD9 RID: 16345
		private bool m_IsCompleted;

		// Token: 0x04003FDA RID: 16346
		private bool m_CallbackExecuted;

		// Token: 0x04003FDB RID: 16347
		private Guid m_JobDefinitionId;

		// Token: 0x04003FDC RID: 16348
		private DateTime m_EndWaitTimeUtc;

		// Token: 0x04003FDD RID: 16349
		private SPTimerJobWaitHandle m_WaitHandle;

		// Token: 0x04003FDE RID: 16350
		private AsyncCallback m_Callback;

		// Token: 0x04003FDF RID: 16351
		private object m_State;

		// Token: 0x04003FE0 RID: 16352
		private object m_SetupLock = new object();

		// Token: 0x04003FE1 RID: 16353
		private object m_CallbackLock = new object();

		// Token: 0x04003FE2 RID: 16354
		private Exception m_FirstLoggedException;
	}
}

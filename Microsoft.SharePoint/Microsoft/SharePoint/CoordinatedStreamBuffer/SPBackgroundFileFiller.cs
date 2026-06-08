using System;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A7F RID: 6783
	internal abstract class SPBackgroundFileFiller : IDisposable
	{
		// Token: 0x06010F5D RID: 69469 RVA: 0x00691C7C File Offset: 0x0068FE7C
		internal SPBackgroundFileFiller(string scopeName, SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState, int pageSize, SPCoordinatedStreamBuffer csb)
		{
			this.m_cbPageSize = pageSize;
			this.m_csb = csb;
			this.m_lock = new object();
			this.m_exception = null;
			this.m_status = SPBackgroundFileFiller.Status.Paused;
			this.m_areShutdown = null;
			this.m_diagState = diagState;
			this.m_fillMgr = fillerMgr;
			if (this.m_fillMgr != null)
			{
				this.m_fillMgr.AddRef();
			}
			if (parentScope == null)
			{
				parentScope = SPMonitoredScope.GetCurrentNotLike("Filler");
			}
			this.m_scope = SPMonitoredScopeFactory.CreateWithSpecificParent(4736198U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, scopeName, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, parentScope, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(2147483647U),
				new SPSqlQueryCounter(15),
				new SPCPUCycleCounter()
			});
		}

		// Token: 0x06010F5E RID: 69470 RVA: 0x00691D37 File Offset: 0x0068FF37
		protected IDisposable SetDiagnosticsInThread()
		{
			return new SPAsyncThreadDiagnosticsContext(this.m_diagState);
		}

		// Token: 0x17005399 RID: 21401
		// (get) Token: 0x06010F5F RID: 69471 RVA: 0x00691D44 File Offset: 0x0068FF44
		protected SPDiagnosticsState DiagnosticsState
		{
			get
			{
				return this.m_diagState;
			}
		}

		// Token: 0x1700539A RID: 21402
		// (get) Token: 0x06010F60 RID: 69472 RVA: 0x00691D4C File Offset: 0x0068FF4C
		protected SPMonitoredScope ForegroundScope
		{
			get
			{
				return this.m_scope as SPMonitoredScope;
			}
		}

		// Token: 0x06010F61 RID: 69473 RVA: 0x00691D5C File Offset: 0x0068FF5C
		internal void Fill()
		{
			SPBackgroundFileFiller.Status status = SPBackgroundFileFiller.Status.Paused;
			Exception ex = null;
			try
			{
				lock (this.m_lock)
				{
					status = this.m_status;
					ex = this.m_exception;
					if (status == SPBackgroundFileFiller.Status.Paused && ex == null)
					{
						this.m_status = SPBackgroundFileFiller.Status.Filling;
					}
				}
			}
			finally
			{
				if (status == SPBackgroundFileFiller.Status.Paused && ex == null && this.m_fillMgr != null)
				{
					this.m_fillMgr.Increment();
				}
			}
			if (ex != null)
			{
				throw ex;
			}
			if (status == SPBackgroundFileFiller.Status.Paused)
			{
				this.DoNextOperation();
			}
		}

		// Token: 0x06010F62 RID: 69474 RVA: 0x00691DF4 File Offset: 0x0068FFF4
		internal virtual void Pause()
		{
			SPBackgroundFileFiller.Status status = SPBackgroundFileFiller.Status.Paused;
			try
			{
				lock (this.m_lock)
				{
					status = this.m_status;
					if (this.m_status == SPBackgroundFileFiller.Status.Filling)
					{
						this.m_status = SPBackgroundFileFiller.Status.Paused;
					}
				}
			}
			finally
			{
				if (status == SPBackgroundFileFiller.Status.Filling && this.m_fillMgr != null)
				{
					this.m_fillMgr.Decrement();
				}
			}
		}

		// Token: 0x06010F63 RID: 69475 RVA: 0x00691E74 File Offset: 0x00690074
		protected void DoNextOperation()
		{
			SPBackgroundFileFiller.Status status = SPBackgroundFileFiller.Status.Paused;
			lock (this.m_lock)
			{
				status = this.m_status;
			}
			if (status == SPBackgroundFileFiller.Status.Filling)
			{
				this.FillNextChunk();
				return;
			}
			if (status == SPBackgroundFileFiller.Status.ShuttingDown)
			{
				AutoResetEvent autoResetEvent = null;
				lock (this.m_lock)
				{
					autoResetEvent = this.m_areShutdown;
					this.m_areShutdown = null;
				}
				try
				{
					if (this.m_csb != null)
					{
						this.m_csb.DoneFilling();
						this.m_csb = null;
					}
				}
				finally
				{
					if (autoResetEvent != null)
					{
						autoResetEvent.Set();
					}
				}
			}
			SPCoordinatedStreamBuffer csb = this.m_csb;
			if (csb != null)
			{
				csb.WakeForError();
			}
		}

		// Token: 0x06010F64 RID: 69476 RVA: 0x00691F50 File Offset: 0x00690150
		private void FillNextChunk()
		{
			SPInterval spinterval = this.m_csb.GetNextNeededInterval((long)this.m_cbPageSize);
			if (!spinterval.IsEmpty)
			{
				long offsetLeft = spinterval.OffsetLeft;
				long num = spinterval.OffsetRight;
				if (num > offsetLeft + (long)this.m_cbPageSize)
				{
					num = offsetLeft + (long)this.m_cbPageSize;
				}
				spinterval = SPInterval.FromEndpoints(offsetLeft, num);
				this.StartNextFill(spinterval);
				return;
			}
			this.Pause();
			this.DoNextOperation();
		}

		// Token: 0x06010F65 RID: 69477 RVA: 0x00691FB8 File Offset: 0x006901B8
		public virtual void Dispose()
		{
			SPBackgroundFileFiller.Status status = SPBackgroundFileFiller.Status.Paused;
			bool flag = false;
			AutoResetEvent autoResetEvent = new AutoResetEvent(false);
			try
			{
				try
				{
					lock (this.m_lock)
					{
						status = this.m_status;
						if (status != SPBackgroundFileFiller.Status.ShuttingDown)
						{
							this.m_status = SPBackgroundFileFiller.Status.ShuttingDown;
							if (this.m_areShutdown == null)
							{
								this.m_areShutdown = autoResetEvent;
								flag = true;
							}
						}
					}
				}
				finally
				{
					if (status == SPBackgroundFileFiller.Status.Filling && this.m_fillMgr != null)
					{
						this.m_fillMgr.Decrement();
					}
				}
				if (status == SPBackgroundFileFiller.Status.Paused)
				{
					this.DoNextOperation();
				}
			}
			finally
			{
				if (flag)
				{
					autoResetEvent.WaitOne();
				}
				autoResetEvent.Close();
				if (this.m_fillMgr != null)
				{
					this.m_fillMgr.Release();
					this.m_fillMgr = null;
				}
			}
			if (this.m_scope != null)
			{
				this.m_scope.Dispose();
				this.m_scope = null;
			}
		}

		// Token: 0x1700539B RID: 21403
		// (get) Token: 0x06010F66 RID: 69478 RVA: 0x006920AC File Offset: 0x006902AC
		protected SPCoordinatedStreamBuffer StreamBuffer
		{
			get
			{
				return this.m_csb;
			}
		}

		// Token: 0x06010F67 RID: 69479 RVA: 0x006920B4 File Offset: 0x006902B4
		protected void RecordException(Exception e)
		{
			try
			{
				if (e.Message != SPConstants.BlobConcurrencyExceptionMessage)
				{
					ULS.SendTraceTag(846756457U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Background file fill operation caught exception: {0}", new object[] { e.ToString() });
					if (Environment.HasShutdownStarted)
					{
						ULS.SendTraceTag(9204417U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Shutdown started during background file fill operation");
					}
					this.RecordAdditionalInformationForException(e);
				}
				else
				{
					ULS.SendTraceTag(6325133U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Background file fill operation failed because the file was updated during the read: {0}", new object[] { e.ToString() });
				}
				lock (this.m_lock)
				{
					this.m_exception = e;
				}
				this.Pause();
				this.DoNextOperation();
			}
			catch (Exception ex)
			{
				try
				{
					ULS.SendTraceTag(1731227760U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "RecordException caught an unexpected exception {0}", new object[] { ex.ToString() });
				}
				catch
				{
				}
			}
		}

		// Token: 0x06010F68 RID: 69480
		protected abstract void StartNextFill(SPInterval iNext);

		// Token: 0x06010F69 RID: 69481 RVA: 0x006921D8 File Offset: 0x006903D8
		protected virtual void RecordAdditionalInformationForException(Exception e)
		{
		}

		// Token: 0x06010F6A RID: 69482 RVA: 0x006921DA File Offset: 0x006903DA
		protected static int GetAppropriateByteArraySize(int chunkSize)
		{
			if (chunkSize < 64320)
			{
				return chunkSize;
			}
			return 64320;
		}

		// Token: 0x0400AE09 RID: 44553
		private SPCoordinatedStreamBuffer m_csb;

		// Token: 0x0400AE0A RID: 44554
		private int m_cbPageSize;

		// Token: 0x0400AE0B RID: 44555
		private object m_lock;

		// Token: 0x0400AE0C RID: 44556
		private volatile Exception m_exception;

		// Token: 0x0400AE0D RID: 44557
		private volatile SPBackgroundFileFiller.Status m_status;

		// Token: 0x0400AE0E RID: 44558
		private volatile AutoResetEvent m_areShutdown;

		// Token: 0x0400AE0F RID: 44559
		private SPDiagnosticsState m_diagState;

		// Token: 0x0400AE10 RID: 44560
		private SPBackgroundFillerManager m_fillMgr;

		// Token: 0x0400AE11 RID: 44561
		private IDisposable m_scope;

		// Token: 0x02001A80 RID: 6784
		private enum Status
		{
			// Token: 0x0400AE13 RID: 44563
			Paused,
			// Token: 0x0400AE14 RID: 44564
			Filling,
			// Token: 0x0400AE15 RID: 44565
			ShuttingDown
		}
	}
}

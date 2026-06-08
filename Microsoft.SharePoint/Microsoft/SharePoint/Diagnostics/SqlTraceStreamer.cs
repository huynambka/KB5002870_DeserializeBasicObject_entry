using System;
using System.Data.SqlClient;
using System.Threading;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019E1 RID: 6625
	internal class SqlTraceStreamer : IDisposable
	{
		// Token: 0x06010B3A RID: 68410 RVA: 0x006763EC File Offset: 0x006745EC
		internal void OnEvent(SqlTraceOnEvent handler)
		{
			this.eventHandler = handler;
		}

		// Token: 0x06010B3B RID: 68411 RVA: 0x006763F5 File Offset: 0x006745F5
		public void Dispose()
		{
			if (this.m_Lock != null)
			{
				this.m_Lock.Dispose();
				this.m_Lock = null;
			}
			if (this.connection != null)
			{
				this.connection.Dispose();
				this.connection = null;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x170052D2 RID: 21202
		// (get) Token: 0x06010B3C RID: 68412 RVA: 0x00676431 File Offset: 0x00674631
		internal bool IsTracing
		{
			get
			{
				return this.isTracing;
			}
		}

		// Token: 0x170052D3 RID: 21203
		// (get) Token: 0x06010B3D RID: 68413 RVA: 0x00676439 File Offset: 0x00674639
		internal int TraceId
		{
			get
			{
				return this.connection.TraceID;
			}
		}

		// Token: 0x06010B3E RID: 68414 RVA: 0x00676446 File Offset: 0x00674646
		internal SqlTraceStreamer()
		{
			this.eventHandler = new SqlTraceOnEvent(SqlTraceStreamer.DefaultHandler);
		}

		// Token: 0x06010B3F RID: 68415 RVA: 0x0067646B File Offset: 0x0067466B
		internal void Init(SqlTraceParameters parameters)
		{
			this.connection = new SqlTraceHelper(parameters);
			this.connection.Connect();
			this.connection.CreateTrace();
		}

		// Token: 0x06010B40 RID: 68416 RVA: 0x00676490 File Offset: 0x00674690
		private static bool DefaultHandler(SqlTraceEvent sqlTraceEvent)
		{
			return true;
		}

		// Token: 0x06010B41 RID: 68417 RVA: 0x00676494 File Offset: 0x00674694
		internal SqlTraceEvent GetNextEvent()
		{
			byte[] array;
			for (;;)
			{
				this.mySqlReader.Read();
				int @int = this.mySqlReader.GetInt32(1);
				array = new byte[@int];
				this.mySqlReader.GetBytes(2, 0L, array, 0, @int);
				SqlTraceColumns int2 = (SqlTraceColumns)this.mySqlReader.GetInt32(0);
				if (int2 == SqlTraceColumns.EndEvent)
				{
					goto IL_00A1;
				}
				switch (int2)
				{
				case SqlTraceColumns.StartEvent:
					if (this.currentEvent != null)
					{
						goto Block_2;
					}
					this.currentEvent = new SqlTraceEvent((SqlTraceEvents)array[0]);
					continue;
				case SqlTraceColumns.EndOfTrace:
					goto IL_00B1;
				case SqlTraceColumns.U65530:
					continue;
				}
				if (this.currentEvent != null)
				{
					this.currentEvent[this.mySqlReader.GetInt32(0)] = array;
				}
			}
			Block_2:
			SqlTraceEvent sqlTraceEvent = this.currentEvent;
			this.currentEvent = new SqlTraceEvent((SqlTraceEvents)array[0]);
			return sqlTraceEvent;
			IL_00A1:
			sqlTraceEvent = this.currentEvent;
			this.currentEvent = null;
			return sqlTraceEvent;
			IL_00B1:
			return null;
		}

		// Token: 0x06010B42 RID: 68418 RVA: 0x0067657C File Offset: 0x0067477C
		private void DoIt()
		{
			try
			{
				if (this.connection != null)
				{
					this.isTracing = true;
					this.mySqlReader = this.connection.StartAsyncTraceListener();
					SqlTraceEvent sqlTraceEvent;
					for (sqlTraceEvent = this.GetNextEvent(); sqlTraceEvent == null; sqlTraceEvent = this.GetNextEvent())
					{
					}
					bool flag = true;
					while (sqlTraceEvent != null && this.isTracing)
					{
						if (this.m_Lock.TryEnterReadLock(10000))
						{
							try
							{
								if (this.isTracing)
								{
									flag = this.eventHandler(sqlTraceEvent);
								}
							}
							finally
							{
								this.m_Lock.ExitReadLock();
							}
						}
						if (!flag)
						{
							break;
						}
						sqlTraceEvent = this.GetNextEvent();
					}
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch
			{
			}
		}

		// Token: 0x06010B43 RID: 68419 RVA: 0x00676640 File Offset: 0x00674840
		internal bool Start()
		{
			if (this.connection == null)
			{
				return false;
			}
			this.isTracing = this.connection.StartAsyncTrace();
			if (this.isTracing)
			{
				ThreadStart threadStart = new ThreadStart(this.DoIt);
				this.workerThread = new Thread(threadStart);
				this.workerThread.IsBackground = true;
				this.workerThread.Start();
				Thread.Sleep(0);
			}
			return this.isTracing;
		}

		// Token: 0x06010B44 RID: 68420 RVA: 0x006766AC File Offset: 0x006748AC
		internal bool Stop()
		{
			try
			{
				if (this.connection != null && !this.connection.IsStopped && this.m_Lock.TryEnterReadLock(10000))
				{
					try
					{
						this.isTracing = !this.connection.StopTrace();
					}
					finally
					{
						this.m_Lock.ExitReadLock();
					}
				}
				if (this.workerThread != null && this.m_Lock.TryEnterWriteLock(10000))
				{
					try
					{
						this.workerThread.Abort();
						this.workerThread = null;
					}
					finally
					{
						this.m_Lock.ExitWriteLock();
					}
				}
			}
			catch
			{
			}
			return !this.isTracing;
		}

		// Token: 0x0400AB69 RID: 43881
		private SqlTraceEvent currentEvent;

		// Token: 0x0400AB6A RID: 43882
		private SqlTraceHelper connection;

		// Token: 0x0400AB6B RID: 43883
		private SqlTraceOnEvent eventHandler;

		// Token: 0x0400AB6C RID: 43884
		private SqlDataReader mySqlReader;

		// Token: 0x0400AB6D RID: 43885
		private Thread workerThread;

		// Token: 0x0400AB6E RID: 43886
		private bool isTracing;

		// Token: 0x0400AB6F RID: 43887
		private ReaderWriterLockSlim m_Lock = new ReaderWriterLockSlim();
	}
}

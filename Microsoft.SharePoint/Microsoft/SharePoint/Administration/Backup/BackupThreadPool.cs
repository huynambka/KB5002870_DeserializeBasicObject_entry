using System;
using System.Threading;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C8B RID: 3211
	internal sealed class BackupThreadPool
	{
		// Token: 0x06008A0B RID: 35339 RVA: 0x003D1BB4 File Offset: 0x003CFDB4
		public BackupThreadPool(int value)
		{
			if (value < 1 || value > 10)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.m_ThreadPool = new BackupThread[value];
		}

		// Token: 0x1700293C RID: 10556
		// (get) Token: 0x06008A0C RID: 35340 RVA: 0x003D1BD7 File Offset: 0x003CFDD7
		internal BackupThread[] Threads
		{
			get
			{
				return this.m_ThreadPool;
			}
		}

		// Token: 0x1700293D RID: 10557
		// (get) Token: 0x06008A0D RID: 35341 RVA: 0x003D1BDF File Offset: 0x003CFDDF
		// (set) Token: 0x06008A0E RID: 35342 RVA: 0x003D1BE7 File Offset: 0x003CFDE7
		public bool HasFailure
		{
			get
			{
				return this.m_HasFailure;
			}
			set
			{
				this.m_HasFailure = value;
			}
		}

		// Token: 0x1700293E RID: 10558
		// (get) Token: 0x06008A0F RID: 35343 RVA: 0x003D1BF0 File Offset: 0x003CFDF0
		public int Count
		{
			get
			{
				return this.Threads.Length;
			}
		}

		// Token: 0x06008A10 RID: 35344 RVA: 0x003D1BFC File Offset: 0x003CFDFC
		public void Add(BackupThread newThread)
		{
			if (newThread.Node.CurrentPhase == SPBackupRestorePhaseType.Error)
			{
				return;
			}
			this.WaitForOne();
			int num = this.EmptySpace();
			this.Threads[num] = newThread;
			newThread.Index = num;
			newThread.ThreadPool = this;
			newThread.Start();
		}

		// Token: 0x06008A11 RID: 35345 RVA: 0x003D1C44 File Offset: 0x003CFE44
		public bool IsEmpty()
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this.Threads[i] != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06008A12 RID: 35346 RVA: 0x003D1C6F File Offset: 0x003CFE6F
		public void WaitForOne()
		{
			while (this.EmptySpace() == -1)
			{
				this.Sleep();
			}
		}

		// Token: 0x06008A13 RID: 35347 RVA: 0x003D1C82 File Offset: 0x003CFE82
		public void WaitForAll()
		{
			while (!this.IsEmpty())
			{
				this.Sleep();
			}
		}

		// Token: 0x06008A14 RID: 35348 RVA: 0x003D1C94 File Offset: 0x003CFE94
		private int EmptySpace()
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this.Threads[i] == null)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06008A15 RID: 35349 RVA: 0x003D1CBF File Offset: 0x003CFEBF
		private void Sleep()
		{
			Thread.Sleep(10);
		}

		// Token: 0x04004D9E RID: 19870
		private const int MaxThreads = 10;

		// Token: 0x04004D9F RID: 19871
		private BackupThread[] m_ThreadPool;

		// Token: 0x04004DA0 RID: 19872
		private bool m_HasFailure;
	}
}

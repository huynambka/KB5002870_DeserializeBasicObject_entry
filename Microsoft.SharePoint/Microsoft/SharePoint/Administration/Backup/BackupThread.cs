using System;
using System.Threading;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C8C RID: 3212
	internal sealed class BackupThread
	{
		// Token: 0x06008A16 RID: 35350 RVA: 0x003D1CC8 File Offset: 0x003CFEC8
		public BackupThread(SPBackupRestore backup, SPBackupRestoreObject brObject, string functionName)
		{
			this.m_Backup = backup;
			this.m_Node = brObject;
			this.m_Function = functionName;
		}

		// Token: 0x1700293F RID: 10559
		// (get) Token: 0x06008A17 RID: 35351 RVA: 0x003D1CE5 File Offset: 0x003CFEE5
		internal string FunctionName
		{
			get
			{
				return this.m_Function;
			}
		}

		// Token: 0x17002940 RID: 10560
		// (get) Token: 0x06008A18 RID: 35352 RVA: 0x003D1CED File Offset: 0x003CFEED
		internal SPBackupRestore BackupRestore
		{
			get
			{
				return this.m_Backup;
			}
		}

		// Token: 0x17002941 RID: 10561
		// (get) Token: 0x06008A19 RID: 35353 RVA: 0x003D1CF5 File Offset: 0x003CFEF5
		internal SPBackupRestoreObject Node
		{
			get
			{
				return this.m_Node;
			}
		}

		// Token: 0x17002942 RID: 10562
		// (get) Token: 0x06008A1A RID: 35354 RVA: 0x003D1CFD File Offset: 0x003CFEFD
		// (set) Token: 0x06008A1B RID: 35355 RVA: 0x003D1D05 File Offset: 0x003CFF05
		internal int Index
		{
			get
			{
				return this.m_Index;
			}
			set
			{
				this.m_Index = value;
			}
		}

		// Token: 0x17002943 RID: 10563
		// (get) Token: 0x06008A1C RID: 35356 RVA: 0x003D1D0E File Offset: 0x003CFF0E
		// (set) Token: 0x06008A1D RID: 35357 RVA: 0x003D1D16 File Offset: 0x003CFF16
		internal BackupThreadPool ThreadPool
		{
			get
			{
				return this.m_ThreadPool;
			}
			set
			{
				this.m_ThreadPool = value;
			}
		}

		// Token: 0x06008A1E RID: 35358 RVA: 0x003D1D1F File Offset: 0x003CFF1F
		public void Start()
		{
			if (SPBackupRestoreJobDefinition.IsRunningOnCurrentThread)
			{
				SPAdministrationServiceJobDefinition.StartBackupRestoreThread(new ThreadStart(this.Run));
				return;
			}
			this.m_Thread = new Thread(new ThreadStart(this.Run));
			this.m_Thread.Start();
		}

		// Token: 0x06008A1F RID: 35359 RVA: 0x003D1D5C File Offset: 0x003CFF5C
		private void Run()
		{
			if (!this.BackupRestore.RunFunction(this.Node, this.FunctionName))
			{
				this.ThreadPool.HasFailure = true;
			}
			this.ThreadPool.Threads[this.Index] = null;
			this.ThreadPool = null;
		}

		// Token: 0x04004DA1 RID: 19873
		private SPBackupRestore m_Backup;

		// Token: 0x04004DA2 RID: 19874
		private Thread m_Thread;

		// Token: 0x04004DA3 RID: 19875
		private string m_Function;

		// Token: 0x04004DA4 RID: 19876
		private SPBackupRestoreObject m_Node;

		// Token: 0x04004DA5 RID: 19877
		private int m_Index;

		// Token: 0x04004DA6 RID: 19878
		private BackupThreadPool m_ThreadPool;
	}
}

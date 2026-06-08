using System;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C84 RID: 3204
	internal sealed class GenericBackupRestore : IBackupRestore
	{
		// Token: 0x0600898E RID: 35214 RVA: 0x003CF1CF File Offset: 0x003CD3CF
		public GenericBackupRestore(string errorMessage)
		{
			this.ErrorMessage = errorMessage;
		}

		// Token: 0x17002912 RID: 10514
		// (get) Token: 0x0600898F RID: 35215 RVA: 0x003CF1DE File Offset: 0x003CD3DE
		// (set) Token: 0x06008990 RID: 35216 RVA: 0x003CF1E6 File Offset: 0x003CD3E6
		public Guid Id
		{
			get
			{
				return this.m_Id;
			}
			set
			{
				this.m_Id = value;
			}
		}

		// Token: 0x17002913 RID: 10515
		// (get) Token: 0x06008991 RID: 35217 RVA: 0x003CF1EF File Offset: 0x003CD3EF
		// (set) Token: 0x06008992 RID: 35218 RVA: 0x003CF1F7 File Offset: 0x003CD3F7
		public string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17002914 RID: 10516
		// (get) Token: 0x06008993 RID: 35219 RVA: 0x003CF200 File Offset: 0x003CD400
		// (set) Token: 0x06008994 RID: 35220 RVA: 0x003CF208 File Offset: 0x003CD408
		public string ErrorMessage
		{
			get
			{
				return this.m_ErrorMessage;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentNullException("value");
				}
				this.m_ErrorMessage = value;
			}
		}

		// Token: 0x17002915 RID: 10517
		// (get) Token: 0x06008995 RID: 35221 RVA: 0x003CF224 File Offset: 0x003CD424
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17002916 RID: 10518
		// (get) Token: 0x06008996 RID: 35222 RVA: 0x003CF228 File Offset: 0x003CD428
		// (set) Token: 0x06008997 RID: 35223 RVA: 0x003CF22B File Offset: 0x003CD42B
		public bool CanSelectForBackup
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x17002917 RID: 10519
		// (get) Token: 0x06008998 RID: 35224 RVA: 0x003CF22D File Offset: 0x003CD42D
		// (set) Token: 0x06008999 RID: 35225 RVA: 0x003CF230 File Offset: 0x003CD430
		public bool CanSelectForRestore
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x17002918 RID: 10520
		// (get) Token: 0x0600899A RID: 35226 RVA: 0x003CF232 File Offset: 0x003CD432
		public bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600899B RID: 35227 RVA: 0x003CF235 File Offset: 0x003CD435
		public bool OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x0600899C RID: 35228 RVA: 0x003CF238 File Offset: 0x003CD438
		public bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			return false;
		}

		// Token: 0x0600899D RID: 35229 RVA: 0x003CF23B File Offset: 0x003CD43B
		public bool OnBackup(object sender, SPBackupInformation info)
		{
			return false;
		}

		// Token: 0x0600899E RID: 35230 RVA: 0x003CF23E File Offset: 0x003CD43E
		public bool OnBackupComplete(object sender, SPBackupInformation info)
		{
			return false;
		}

		// Token: 0x0600899F RID: 35231 RVA: 0x003CF241 File Offset: 0x003CD441
		public bool OnPreRestore(object sender, SPRestoreInformation info)
		{
			return true;
		}

		// Token: 0x060089A0 RID: 35232 RVA: 0x003CF244 File Offset: 0x003CD444
		public bool OnRestore(object sender, SPRestoreInformation info)
		{
			return false;
		}

		// Token: 0x060089A1 RID: 35233 RVA: 0x003CF247 File Offset: 0x003CD447
		public bool OnPostRestore(object sender, SPRestoreInformation info)
		{
			return false;
		}

		// Token: 0x060089A2 RID: 35234 RVA: 0x003CF24A File Offset: 0x003CD44A
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			throw new SPException();
		}

		// Token: 0x060089A3 RID: 35235 RVA: 0x003CF251 File Offset: 0x003CD451
		internal void RegisterErrorMessage(SPBackupRestoreInformation info)
		{
			info.FailureMessage = this.ErrorMessage;
		}

		// Token: 0x04004D7C RID: 19836
		private Guid m_Id;

		// Token: 0x04004D7D RID: 19837
		private string m_Name;

		// Token: 0x04004D7E RID: 19838
		private string m_ErrorMessage;
	}
}

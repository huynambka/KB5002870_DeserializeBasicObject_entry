using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CA2 RID: 3234
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPBackupRestoreConsoleObject
	{
		// Token: 0x06008AB5 RID: 35509 RVA: 0x003D4F9A File Offset: 0x003D319A
		internal SPBackupRestoreConsoleObject(SPBackupRestore backupRestore, SPBackupRestoreHistory history)
		{
			this.m_BackupRestore = backupRestore;
			this.m_History = history;
			this.m_LastAccessed = DateTime.UtcNow;
			this.m_ThreadErrorMessage = string.Empty;
		}

		// Token: 0x17002964 RID: 10596
		// (get) Token: 0x06008AB6 RID: 35510 RVA: 0x003D4FC6 File Offset: 0x003D31C6
		internal DateTime LastAccessed
		{
			get
			{
				return this.m_LastAccessed;
			}
		}

		// Token: 0x17002965 RID: 10597
		// (get) Token: 0x06008AB7 RID: 35511 RVA: 0x003D4FCE File Offset: 0x003D31CE
		internal SPBackupRestore BackupRestore
		{
			get
			{
				this.UpdateTime();
				return this.m_BackupRestore;
			}
		}

		// Token: 0x17002966 RID: 10598
		// (get) Token: 0x06008AB8 RID: 35512 RVA: 0x003D4FDC File Offset: 0x003D31DC
		internal SPBackupRestoreHistory History
		{
			get
			{
				this.UpdateTime();
				return this.m_History;
			}
		}

		// Token: 0x17002967 RID: 10599
		// (get) Token: 0x06008AB9 RID: 35513 RVA: 0x003D4FEC File Offset: 0x003D31EC
		public bool BackupWasConfigurationOnly
		{
			get
			{
				SPRestore sprestore = this.m_BackupRestore as SPRestore;
				return sprestore != null && sprestore.BackupWasConfigurationOnly;
			}
		}

		// Token: 0x17002968 RID: 10600
		// (get) Token: 0x06008ABA RID: 35514 RVA: 0x003D5010 File Offset: 0x003D3210
		public bool IsBackup
		{
			get
			{
				return this.m_BackupRestore.IsBackup;
			}
		}

		// Token: 0x17002969 RID: 10601
		// (get) Token: 0x06008ABB RID: 35515 RVA: 0x003D501D File Offset: 0x003D321D
		public uint WarningCount
		{
			get
			{
				return this.m_BackupRestore.WarningCount;
			}
		}

		// Token: 0x1700296A RID: 10602
		// (get) Token: 0x06008ABC RID: 35516 RVA: 0x003D502A File Offset: 0x003D322A
		public uint ErrorCount
		{
			get
			{
				return this.m_BackupRestore.ErrorCount;
			}
		}

		// Token: 0x1700296B RID: 10603
		// (get) Token: 0x06008ABD RID: 35517 RVA: 0x003D5037 File Offset: 0x003D3237
		public Guid Id
		{
			get
			{
				return this.m_BackupRestore.Id;
			}
		}

		// Token: 0x1700296C RID: 10604
		// (get) Token: 0x06008ABE RID: 35518 RVA: 0x003D5044 File Offset: 0x003D3244
		public string Location
		{
			get
			{
				string text;
				if (this.m_BackupRestore.BackupDevice != null)
				{
					text = this.m_BackupRestore.BackupDevice.Location;
				}
				else
				{
					text = string.Empty;
				}
				return text;
			}
		}

		// Token: 0x1700296D RID: 10605
		// (get) Token: 0x06008ABF RID: 35519 RVA: 0x003D5078 File Offset: 0x003D3278
		public SPBackupMethodType BackupMethod
		{
			get
			{
				return this.m_BackupRestore.BackupMethod;
			}
		}

		// Token: 0x1700296E RID: 10606
		// (get) Token: 0x06008AC0 RID: 35520 RVA: 0x003D5088 File Offset: 0x003D3288
		public string LocalizedBackupMethod
		{
			get
			{
				switch (this.m_BackupRestore.BackupMethod)
				{
				case SPBackupMethodType.Full:
					return SPResource.GetString("SPBackupMethodTypeFull", new object[0]);
				case SPBackupMethodType.Differential:
					return SPResource.GetString("SPBackupMethodTypeDifferential", new object[0]);
				}
				return SPResource.GetString("SPBackupMethodTypeNone", new object[0]);
			}
		}

		// Token: 0x1700296F RID: 10607
		// (get) Token: 0x06008AC1 RID: 35521 RVA: 0x003D50E7 File Offset: 0x003D32E7
		public SPRestoreMethodType RestoreMethod
		{
			get
			{
				return this.m_BackupRestore.RestoreMethod;
			}
		}

		// Token: 0x17002970 RID: 10608
		// (get) Token: 0x06008AC2 RID: 35522 RVA: 0x003D50F4 File Offset: 0x003D32F4
		public string RequestedBy
		{
			get
			{
				return this.m_BackupRestore.RequestedBy;
			}
		}

		// Token: 0x17002971 RID: 10609
		// (get) Token: 0x06008AC3 RID: 35523 RVA: 0x003D5101 File Offset: 0x003D3301
		public SPBackupRestorePhaseType CurrentPhase
		{
			get
			{
				this.UpdateTime();
				return this.m_BackupRestore.CurrentProcess;
			}
		}

		// Token: 0x17002972 RID: 10610
		// (get) Token: 0x06008AC4 RID: 35524 RVA: 0x003D5114 File Offset: 0x003D3314
		public int NumberOfItemsCompleted
		{
			get
			{
				this.UpdateTime();
				return this.m_BackupRestore.NumberOfItemsCompleted;
			}
		}

		// Token: 0x17002973 RID: 10611
		// (get) Token: 0x06008AC5 RID: 35525 RVA: 0x003D5127 File Offset: 0x003D3327
		public int TotalItems
		{
			get
			{
				this.UpdateTime();
				return this.m_BackupRestore.TotalBackupRestoreItems;
			}
		}

		// Token: 0x17002974 RID: 10612
		// (get) Token: 0x06008AC6 RID: 35526 RVA: 0x003D513A File Offset: 0x003D333A
		public DateTime StartTime
		{
			get
			{
				this.UpdateTime();
				return this.m_BackupRestore.StartTime;
			}
		}

		// Token: 0x17002975 RID: 10613
		// (get) Token: 0x06008AC7 RID: 35527 RVA: 0x003D514D File Offset: 0x003D334D
		public DateTime FinishTime
		{
			get
			{
				this.UpdateTime();
				return this.m_BackupRestore.FinishTime;
			}
		}

		// Token: 0x17002976 RID: 10614
		// (get) Token: 0x06008AC8 RID: 35528 RVA: 0x003D5160 File Offset: 0x003D3360
		public string Name
		{
			get
			{
				return this.m_BackupRestore.Name;
			}
		}

		// Token: 0x17002977 RID: 10615
		// (get) Token: 0x06008AC9 RID: 35529 RVA: 0x003D516D File Offset: 0x003D336D
		public string TopComponent
		{
			get
			{
				return this.m_BackupRestore.TopComponent;
			}
		}

		// Token: 0x17002978 RID: 10616
		// (get) Token: 0x06008ACA RID: 35530 RVA: 0x003D517A File Offset: 0x003D337A
		public string ParentTopComponent
		{
			get
			{
				this.UpdateTime();
				return this.m_BackupRestore.ParentTopComponent;
			}
		}

		// Token: 0x17002979 RID: 10617
		// (get) Token: 0x06008ACB RID: 35531 RVA: 0x003D518D File Offset: 0x003D338D
		public bool IsFailure
		{
			get
			{
				this.UpdateTime();
				return this.m_BackupRestore.IsFailure;
			}
		}

		// Token: 0x1700297A RID: 10618
		// (get) Token: 0x06008ACC RID: 35532 RVA: 0x003D51A0 File Offset: 0x003D33A0
		public string FailureMessage
		{
			get
			{
				this.UpdateTime();
				return this.m_BackupRestore.FailureMessage;
			}
		}

		// Token: 0x1700297B RID: 10619
		// (get) Token: 0x06008ACD RID: 35533 RVA: 0x003D51B3 File Offset: 0x003D33B3
		public bool HasThreadError
		{
			get
			{
				return !string.IsNullOrEmpty(this.m_ThreadErrorMessage);
			}
		}

		// Token: 0x1700297C RID: 10620
		// (get) Token: 0x06008ACE RID: 35534 RVA: 0x003D51C3 File Offset: 0x003D33C3
		// (set) Token: 0x06008ACF RID: 35535 RVA: 0x003D51CB File Offset: 0x003D33CB
		public string ThreadErrorMessage
		{
			get
			{
				return this.m_ThreadErrorMessage;
			}
			internal set
			{
				this.m_ThreadErrorMessage = value;
			}
		}

		// Token: 0x1700297D RID: 10621
		// (get) Token: 0x06008AD0 RID: 35536 RVA: 0x003D51D4 File Offset: 0x003D33D4
		public SPBackupRestoreSettings Settings
		{
			get
			{
				this.UpdateTime();
				return this.m_BackupRestore.Settings;
			}
		}

		// Token: 0x06008AD1 RID: 35537 RVA: 0x003D51E7 File Offset: 0x003D33E7
		private void UpdateTime()
		{
			this.m_LastAccessed = DateTime.UtcNow;
		}

		// Token: 0x04004DFC RID: 19964
		private SPBackupRestore m_BackupRestore;

		// Token: 0x04004DFD RID: 19965
		private SPBackupRestoreHistory m_History;

		// Token: 0x04004DFE RID: 19966
		private DateTime m_LastAccessed;

		// Token: 0x04004DFF RID: 19967
		private string m_ThreadErrorMessage;
	}
}

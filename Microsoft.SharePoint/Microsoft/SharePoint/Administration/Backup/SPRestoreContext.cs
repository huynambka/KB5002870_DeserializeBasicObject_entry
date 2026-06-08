using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CC5 RID: 3269
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPRestoreContext
	{
		// Token: 0x06008C9E RID: 35998 RVA: 0x003DC809 File Offset: 0x003DAA09
		private SPRestoreContext()
		{
		}

		// Token: 0x17002A27 RID: 10791
		// (get) Token: 0x06008C9F RID: 35999 RVA: 0x003DC818 File Offset: 0x003DAA18
		public static SPRestoreContext Current
		{
			get
			{
				SPRestoreContext sprestoreContext = SPThreadContext.GetWithoutCreating<SPRestoreContext>();
				if (sprestoreContext == null)
				{
					sprestoreContext = new SPRestoreContext();
					SPThreadContext.Set<SPRestoreContext>(sprestoreContext);
				}
				return sprestoreContext;
			}
		}

		// Token: 0x17002A28 RID: 10792
		// (get) Token: 0x06008CA0 RID: 36000 RVA: 0x003DC83B File Offset: 0x003DAA3B
		public bool IsRunning
		{
			get
			{
				return this.m_BackupRestorePhase == SPBackupRestorePhaseType.OnPreRestore || this.m_BackupRestorePhase == SPBackupRestorePhaseType.OnRestore || this.m_BackupRestorePhase == SPBackupRestorePhaseType.OnPostRestore;
			}
		}

		// Token: 0x17002A29 RID: 10793
		// (get) Token: 0x06008CA1 RID: 36001 RVA: 0x003DC85A File Offset: 0x003DAA5A
		// (set) Token: 0x06008CA2 RID: 36002 RVA: 0x003DC862 File Offset: 0x003DAA62
		public SPBackupRestorePhaseType Phase
		{
			get
			{
				return this.m_BackupRestorePhase;
			}
			internal set
			{
				this.m_BackupRestorePhase = value;
			}
		}

		// Token: 0x04004E9D RID: 20125
		private SPBackupRestorePhaseType m_BackupRestorePhase = SPBackupRestorePhaseType.NotStarted;
	}
}

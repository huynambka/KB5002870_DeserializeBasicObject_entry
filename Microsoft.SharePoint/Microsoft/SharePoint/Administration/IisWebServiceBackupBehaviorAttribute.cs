using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B22 RID: 2850
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class IisWebServiceBackupBehaviorAttribute : Attribute
	{
		// Token: 0x06007A2B RID: 31275 RVA: 0x00385D3C File Offset: 0x00383F3C
		internal IisWebServiceBackupBehaviorAttribute(bool initialFlagValue)
		{
			this.m_CanSelectForBackup = true;
			this.m_CanSelectForRestore = true;
			this.m_SupportsBackupRestore = initialFlagValue;
		}

		// Token: 0x1700238D RID: 9101
		// (get) Token: 0x06007A2C RID: 31276 RVA: 0x00385D59 File Offset: 0x00383F59
		// (set) Token: 0x06007A2D RID: 31277 RVA: 0x00385D61 File Offset: 0x00383F61
		public virtual bool CanSelectForBackup
		{
			get
			{
				return this.m_CanSelectForBackup;
			}
			set
			{
				this.m_CanSelectForBackup = value;
			}
		}

		// Token: 0x1700238E RID: 9102
		// (get) Token: 0x06007A2E RID: 31278 RVA: 0x00385D6A File Offset: 0x00383F6A
		public virtual ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x1700238F RID: 9103
		// (get) Token: 0x06007A2F RID: 31279 RVA: 0x00385D6E File Offset: 0x00383F6E
		// (set) Token: 0x06007A30 RID: 31280 RVA: 0x00385D76 File Offset: 0x00383F76
		public virtual bool CanSelectForRestore
		{
			get
			{
				return this.m_CanSelectForRestore;
			}
			set
			{
				this.m_CanSelectForRestore = value;
			}
		}

		// Token: 0x17002390 RID: 9104
		// (get) Token: 0x06007A31 RID: 31281 RVA: 0x00385D7F File Offset: 0x00383F7F
		public virtual bool CanRenameOnRestore
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06007A32 RID: 31282 RVA: 0x00385D82 File Offset: 0x00383F82
		public virtual bool OnAbort(object sender, SPBackupRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06007A33 RID: 31283 RVA: 0x00385D85 File Offset: 0x00383F85
		public virtual bool OnPrepareBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06007A34 RID: 31284 RVA: 0x00385D88 File Offset: 0x00383F88
		public virtual bool OnBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06007A35 RID: 31285 RVA: 0x00385D8B File Offset: 0x00383F8B
		public virtual bool OnBackupComplete(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06007A36 RID: 31286 RVA: 0x00385D8E File Offset: 0x00383F8E
		public virtual void AddChildObjects(SPBackupRestoreObject self)
		{
		}

		// Token: 0x06007A37 RID: 31287 RVA: 0x00385D90 File Offset: 0x00383F90
		public virtual bool OnPreRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06007A38 RID: 31288 RVA: 0x00385D93 File Offset: 0x00383F93
		public virtual bool OnRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06007A39 RID: 31289 RVA: 0x00385D96 File Offset: 0x00383F96
		public virtual bool OnPostRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x17002391 RID: 9105
		// (get) Token: 0x06007A3A RID: 31290 RVA: 0x00385D99 File Offset: 0x00383F99
		internal bool SupportsBackupRestore
		{
			get
			{
				return this.m_SupportsBackupRestore;
			}
		}

		// Token: 0x0400454B RID: 17739
		private bool m_SupportsBackupRestore;

		// Token: 0x0400454C RID: 17740
		private bool m_CanSelectForBackup;

		// Token: 0x0400454D RID: 17741
		private bool m_CanSelectForRestore;
	}
}

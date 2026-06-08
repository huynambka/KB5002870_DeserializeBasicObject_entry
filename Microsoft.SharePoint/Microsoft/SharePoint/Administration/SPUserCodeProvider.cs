using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F8B RID: 8075
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPUserCodeProvider : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x06013E9A RID: 81562 RVA: 0x007B56CE File Offset: 0x007B38CE
		protected SPUserCodeProvider()
		{
		}

		// Token: 0x06013E9B RID: 81563 RVA: 0x007B56D6 File Offset: 0x007B38D6
		protected SPUserCodeProvider(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x17006022 RID: 24610
		// (get) Token: 0x06013E9C RID: 81564 RVA: 0x007B56E0 File Offset: 0x007B38E0
		public Guid ProviderId
		{
			get
			{
				if (this.providerId == Guid.Empty)
				{
					this.providerId = base.GetType().GUID;
				}
				return this.providerId;
			}
		}

		// Token: 0x17006023 RID: 24611
		// (get) Token: 0x06013E9D RID: 81565
		protected abstract bool CanSelectForBackupRestore { get; }

		// Token: 0x17006024 RID: 24612
		// (get) Token: 0x06013E9E RID: 81566 RVA: 0x007B570B File Offset: 0x007B390B
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17006025 RID: 24613
		// (get) Token: 0x06013E9F RID: 81567 RVA: 0x007B570F File Offset: 0x007B390F
		// (set) Token: 0x06013EA0 RID: 81568 RVA: 0x007B5717 File Offset: 0x007B3917
		public bool CanSelectForBackup
		{
			get
			{
				return this.CanSelectForBackupRestore;
			}
			set
			{
			}
		}

		// Token: 0x17006026 RID: 24614
		// (get) Token: 0x06013EA1 RID: 81569 RVA: 0x007B5719 File Offset: 0x007B3919
		public bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006027 RID: 24615
		// (get) Token: 0x06013EA2 RID: 81570 RVA: 0x007B571C File Offset: 0x007B391C
		// (set) Token: 0x06013EA3 RID: 81571 RVA: 0x007B5724 File Offset: 0x007B3924
		public bool CanSelectForRestore
		{
			get
			{
				return this.CanSelectForBackupRestore;
			}
			set
			{
			}
		}

		// Token: 0x06013EA4 RID: 81572 RVA: 0x007B5726 File Offset: 0x007B3926
		public bool OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06013EA5 RID: 81573 RVA: 0x007B5729 File Offset: 0x007B3929
		public bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			Verify.ArgumentNotNullTag(1717908849U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			return true;
		}

		// Token: 0x06013EA6 RID: 81574 RVA: 0x007B5741 File Offset: 0x007B3941
		public bool OnBackup(object sender, SPBackupInformation info)
		{
			Verify.ArgumentNotNullTag(1717908850U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x06013EA7 RID: 81575 RVA: 0x007B5761 File Offset: 0x007B3961
		public bool OnBackupComplete(object sender, SPBackupInformation info)
		{
			Verify.ArgumentNotNullTag(1717908851U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06013EA8 RID: 81576 RVA: 0x007B5781 File Offset: 0x007B3981
		public bool OnPreRestore(object sender, SPRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06013EA9 RID: 81577 RVA: 0x007B5784 File Offset: 0x007B3984
		public virtual bool OnRestore(object sender, SPRestoreInformation info)
		{
			Verify.ArgumentNotNullTag(1717908852U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x06013EAA RID: 81578 RVA: 0x007B57A4 File Offset: 0x007B39A4
		public bool OnPostRestore(object sender, SPRestoreInformation info)
		{
			Verify.ArgumentNotNullTag(1717908853U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06013EAB RID: 81579 RVA: 0x007B57C4 File Offset: 0x007B39C4
		protected virtual void OnAddBackupObjects(SPBackupRestoreObject self)
		{
		}

		// Token: 0x06013EAC RID: 81580 RVA: 0x007B57C8 File Offset: 0x007B39C8
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			Verify.ArgumentNotNullTag(1717908854U, ULSCat.msoulscat_WSS_UserCode, parent, "parent");
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			this.OnAddBackupObjects(spbackupRestoreObject);
		}

		// Token: 0x17006028 RID: 24616
		// (get) Token: 0x06013EAD RID: 81581 RVA: 0x007B57F9 File Offset: 0x007B39F9
		public bool CanBackupRestoreAsConfiguration
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400D10D RID: 53517
		private Guid providerId;
	}
}

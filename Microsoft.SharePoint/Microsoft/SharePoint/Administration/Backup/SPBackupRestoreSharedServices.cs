using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CB0 RID: 3248
	internal class SPBackupRestoreSharedServices : SPPersistedUpgradableObject, IBackupRestore
	{
		// Token: 0x06008B73 RID: 35699 RVA: 0x003D757A File Offset: 0x003D577A
		public SPBackupRestoreSharedServices()
		{
		}

		// Token: 0x06008B74 RID: 35700 RVA: 0x003D7582 File Offset: 0x003D5782
		public SPBackupRestoreSharedServices(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x06008B75 RID: 35701 RVA: 0x003D758C File Offset: 0x003D578C
		public SPBackupRestoreSharedServices(SPPersistedObject parent)
			: this(SPResource.GetString("SharedServicesTypeName", new object[0]), parent)
		{
		}

		// Token: 0x170029C9 RID: 10697
		// (get) Token: 0x06008B76 RID: 35702 RVA: 0x003D75A5 File Offset: 0x003D57A5
		// (set) Token: 0x06008B77 RID: 35703 RVA: 0x003D75A8 File Offset: 0x003D57A8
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

		// Token: 0x170029CA RID: 10698
		// (get) Token: 0x06008B78 RID: 35704 RVA: 0x003D75AA File Offset: 0x003D57AA
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x170029CB RID: 10699
		// (get) Token: 0x06008B79 RID: 35705 RVA: 0x003D75AE File Offset: 0x003D57AE
		// (set) Token: 0x06008B7A RID: 35706 RVA: 0x003D75B1 File Offset: 0x003D57B1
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

		// Token: 0x170029CC RID: 10700
		// (get) Token: 0x06008B7B RID: 35707 RVA: 0x003D75B3 File Offset: 0x003D57B3
		public bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06008B7C RID: 35708 RVA: 0x003D75B6 File Offset: 0x003D57B6
		public bool OnAbort(object sender, SPBackupRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06008B7D RID: 35709 RVA: 0x003D75B9 File Offset: 0x003D57B9
		public bool OnPrepareBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06008B7E RID: 35710 RVA: 0x003D75BC File Offset: 0x003D57BC
		public bool OnBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06008B7F RID: 35711 RVA: 0x003D75BF File Offset: 0x003D57BF
		public bool OnBackupComplete(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06008B80 RID: 35712 RVA: 0x003D75C4 File Offset: 0x003D57C4
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = new SPBackupRestoreObject(this);
			parent.Information.BackupRestore.SetBackupInformation(spbackupRestoreObject);
			IBackupRestore backupRestore = new SPBackupRestoreSharedServicesApplications(this);
			backupRestore.AddBackupObjects(spbackupRestoreObject);
			IBackupRestore backupRestore2 = new SPBackupRestoreSharedServicesProxies(this);
			backupRestore2.AddBackupObjects(spbackupRestoreObject);
			if (spbackupRestoreObject.Children != null && spbackupRestoreObject.Children.Count > 0)
			{
				parent.AddChild(spbackupRestoreObject);
				spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SharedServicesDescription", new object[0]));
			}
		}

		// Token: 0x06008B81 RID: 35713 RVA: 0x003D7650 File Offset: 0x003D5850
		public bool OnPreRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06008B82 RID: 35714 RVA: 0x003D7653 File Offset: 0x003D5853
		public bool OnRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06008B83 RID: 35715 RVA: 0x003D7656 File Offset: 0x003D5856
		public bool OnPostRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x170029CD RID: 10701
		// (get) Token: 0x06008B84 RID: 35716 RVA: 0x003D7659 File Offset: 0x003D5859
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SharedServicesTypeName", new object[0]);
			}
		}

		// Token: 0x06008B85 RID: 35717 RVA: 0x003D766C File Offset: 0x003D586C
		internal static void CallChildAddBackupObject(object o, SPBackupRestoreObject self)
		{
			try
			{
				IBackupRestore backupRestore = o as IBackupRestore;
				if (backupRestore != null)
				{
					backupRestore.AddBackupObjects(self);
				}
			}
			catch (Exception ex)
			{
				string text = ex.Message + Environment.NewLine + ex.StackTrace;
				ULS.SendTraceTag(1718892129U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, text);
			}
		}
	}
}

using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CB2 RID: 3250
	internal class SPBackupRestoreSharedServicesApplications : SPPersistedUpgradableObject, IBackupRestore
	{
		// Token: 0x06008B98 RID: 35736 RVA: 0x003D78D0 File Offset: 0x003D5AD0
		public SPBackupRestoreSharedServicesApplications()
		{
		}

		// Token: 0x06008B99 RID: 35737 RVA: 0x003D78D8 File Offset: 0x003D5AD8
		public SPBackupRestoreSharedServicesApplications(SPPersistedObject parent)
			: base(SPResource.GetString("SharedServicesApplicationsTypeName", new object[0]), parent)
		{
		}

		// Token: 0x170029D3 RID: 10707
		// (get) Token: 0x06008B9A RID: 35738 RVA: 0x003D78F1 File Offset: 0x003D5AF1
		// (set) Token: 0x06008B9B RID: 35739 RVA: 0x003D78F4 File Offset: 0x003D5AF4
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

		// Token: 0x170029D4 RID: 10708
		// (get) Token: 0x06008B9C RID: 35740 RVA: 0x003D78F6 File Offset: 0x003D5AF6
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x170029D5 RID: 10709
		// (get) Token: 0x06008B9D RID: 35741 RVA: 0x003D78FA File Offset: 0x003D5AFA
		// (set) Token: 0x06008B9E RID: 35742 RVA: 0x003D78FD File Offset: 0x003D5AFD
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

		// Token: 0x170029D6 RID: 10710
		// (get) Token: 0x06008B9F RID: 35743 RVA: 0x003D78FF File Offset: 0x003D5AFF
		public bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06008BA0 RID: 35744 RVA: 0x003D7902 File Offset: 0x003D5B02
		public bool OnAbort(object sender, SPBackupRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06008BA1 RID: 35745 RVA: 0x003D7905 File Offset: 0x003D5B05
		public bool OnPrepareBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06008BA2 RID: 35746 RVA: 0x003D7908 File Offset: 0x003D5B08
		public bool OnBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06008BA3 RID: 35747 RVA: 0x003D790B File Offset: 0x003D5B0B
		public bool OnBackupComplete(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06008BA4 RID: 35748 RVA: 0x003D7910 File Offset: 0x003D5B10
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = new SPBackupRestoreObject(this);
			parent.Information.BackupRestore.SetBackupInformation(spbackupRestoreObject);
			this.AddSPPersistedChildren(spbackupRestoreObject);
			if (spbackupRestoreObject.Children != null && spbackupRestoreObject.Children.Count > 0)
			{
				parent.AddChild(spbackupRestoreObject);
				spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SharedServicesApplicationsDescription", new object[0]));
			}
		}

		// Token: 0x06008BA5 RID: 35749 RVA: 0x003D7987 File Offset: 0x003D5B87
		public bool OnPreRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06008BA6 RID: 35750 RVA: 0x003D798A File Offset: 0x003D5B8A
		public bool OnRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06008BA7 RID: 35751 RVA: 0x003D798D File Offset: 0x003D5B8D
		public bool OnPostRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x170029D7 RID: 10711
		// (get) Token: 0x06008BA8 RID: 35752 RVA: 0x003D7990 File Offset: 0x003D5B90
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SharedServicesApplicationsTypeName", new object[0]);
			}
		}

		// Token: 0x06008BA9 RID: 35753 RVA: 0x003D79A4 File Offset: 0x003D5BA4
		protected void AddSPPersistedChildren(SPBackupRestoreObject self)
		{
			SPServiceCollection services = SPFarm.Local.Services;
			foreach (SPPersistedObject sppersistedObject in services)
			{
				if (sppersistedObject.Id != sppersistedObject.ParentId)
				{
					SPIisWebService spiisWebService = sppersistedObject as SPIisWebService;
					if (null != spiisWebService)
					{
						using (IEnumerator<SPServiceApplication> enumerator2 = spiisWebService.Applications.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								SPServiceApplication spserviceApplication = enumerator2.Current;
								SPIisWebServiceApplication spiisWebServiceApplication = spserviceApplication as SPIisWebServiceApplication;
								if (null != spiisWebServiceApplication && spiisWebServiceApplication.BackupBehavior.SupportsBackupRestore)
								{
									SPBackupRestoreSharedServices.CallChildAddBackupObject(spserviceApplication, self);
								}
							}
							continue;
						}
					}
					SPService spservice = sppersistedObject as SPService;
					if (null != spservice)
					{
						foreach (object obj in spservice.Applications)
						{
							SPBackupRestoreSharedServices.CallChildAddBackupObject(obj, self);
						}
					}
				}
			}
		}
	}
}

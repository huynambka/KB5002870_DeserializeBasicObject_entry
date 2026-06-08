using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CB1 RID: 3249
	internal class SPBackupRestoreSharedServicesProxies : SPPersistedUpgradableObject, IBackupRestore
	{
		// Token: 0x06008B86 RID: 35718 RVA: 0x003D76C8 File Offset: 0x003D58C8
		public SPBackupRestoreSharedServicesProxies()
		{
		}

		// Token: 0x06008B87 RID: 35719 RVA: 0x003D76D0 File Offset: 0x003D58D0
		public SPBackupRestoreSharedServicesProxies(SPPersistedObject parent)
			: base(SPResource.GetString("SharedServicesProxiesTypeName", new object[0]), parent)
		{
		}

		// Token: 0x170029CE RID: 10702
		// (get) Token: 0x06008B88 RID: 35720 RVA: 0x003D76E9 File Offset: 0x003D58E9
		// (set) Token: 0x06008B89 RID: 35721 RVA: 0x003D76EC File Offset: 0x003D58EC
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

		// Token: 0x170029CF RID: 10703
		// (get) Token: 0x06008B8A RID: 35722 RVA: 0x003D76EE File Offset: 0x003D58EE
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x170029D0 RID: 10704
		// (get) Token: 0x06008B8B RID: 35723 RVA: 0x003D76F2 File Offset: 0x003D58F2
		// (set) Token: 0x06008B8C RID: 35724 RVA: 0x003D76F5 File Offset: 0x003D58F5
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

		// Token: 0x170029D1 RID: 10705
		// (get) Token: 0x06008B8D RID: 35725 RVA: 0x003D76F7 File Offset: 0x003D58F7
		public bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06008B8E RID: 35726 RVA: 0x003D76FA File Offset: 0x003D58FA
		public bool OnAbort(object sender, SPBackupRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06008B8F RID: 35727 RVA: 0x003D76FD File Offset: 0x003D58FD
		public bool OnPrepareBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06008B90 RID: 35728 RVA: 0x003D7700 File Offset: 0x003D5900
		public bool OnBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06008B91 RID: 35729 RVA: 0x003D7703 File Offset: 0x003D5903
		public bool OnBackupComplete(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06008B92 RID: 35730 RVA: 0x003D7708 File Offset: 0x003D5908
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

		// Token: 0x06008B93 RID: 35731 RVA: 0x003D777F File Offset: 0x003D597F
		public bool OnPreRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06008B94 RID: 35732 RVA: 0x003D7782 File Offset: 0x003D5982
		public bool OnRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06008B95 RID: 35733 RVA: 0x003D7785 File Offset: 0x003D5985
		public bool OnPostRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x170029D2 RID: 10706
		// (get) Token: 0x06008B96 RID: 35734 RVA: 0x003D7788 File Offset: 0x003D5988
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SharedServicesProxiesTypeName", new object[0]);
			}
		}

		// Token: 0x06008B97 RID: 35735 RVA: 0x003D779C File Offset: 0x003D599C
		protected void AddSPPersistedChildren(SPBackupRestoreObject self)
		{
			SPServiceProxyCollection serviceProxies = SPFarm.Local.ServiceProxies;
			foreach (SPPersistedObject sppersistedObject in serviceProxies)
			{
				if (sppersistedObject.Id != sppersistedObject.ParentId)
				{
					SPIisWebServiceProxy spiisWebServiceProxy = sppersistedObject as SPIisWebServiceProxy;
					if (null != spiisWebServiceProxy)
					{
						using (IEnumerator<SPServiceApplicationProxy> enumerator2 = spiisWebServiceProxy.ApplicationProxies.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								SPServiceApplicationProxy spserviceApplicationProxy = enumerator2.Current;
								SPIisWebServiceApplicationProxy spiisWebServiceApplicationProxy = spserviceApplicationProxy as SPIisWebServiceApplicationProxy;
								if (null != spiisWebServiceApplicationProxy && spiisWebServiceApplicationProxy.BackupBehavior.SupportsBackupRestore)
								{
									SPBackupRestoreSharedServices.CallChildAddBackupObject(spserviceApplicationProxy, self);
								}
							}
							continue;
						}
					}
					SPServiceProxy spserviceProxy = sppersistedObject as SPServiceProxy;
					if (null != spserviceProxy)
					{
						foreach (object obj in spserviceProxy.ApplicationProxies)
						{
							SPBackupRestoreSharedServices.CallChildAddBackupObject(obj, self);
						}
					}
				}
			}
		}
	}
}

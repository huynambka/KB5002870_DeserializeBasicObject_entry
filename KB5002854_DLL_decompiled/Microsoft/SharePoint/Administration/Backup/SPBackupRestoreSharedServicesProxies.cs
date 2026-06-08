using System;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPBackupRestoreSharedServicesProxies : SPPersistedUpgradableObject, IBackupRestore
{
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

	public ulong DiskSizeRequired => 0uL;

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

	public bool CanRenameOnRestore => false;

	public override string TypeName => SPResource.GetString("SharedServicesProxiesTypeName");

	public SPBackupRestoreSharedServicesProxies()
	{
	}

	public SPBackupRestoreSharedServicesProxies(SPPersistedObject parent)
		: base(SPResource.GetString("SharedServicesProxiesTypeName"), parent)
	{
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	public bool OnPrepareBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	public bool OnBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	public bool OnBackupComplete(object sender, SPBackupInformation args)
	{
		return true;
	}

	public void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject sPBackupRestoreObject = new SPBackupRestoreObject(this);
		parent.Information.BackupRestore.SetBackupInformation(sPBackupRestoreObject);
		AddSPPersistedChildren(sPBackupRestoreObject);
		if (sPBackupRestoreObject.Children != null && sPBackupRestoreObject.Children.Count > 0)
		{
			parent.AddChild(sPBackupRestoreObject);
			sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SharedServicesApplicationsDescription"));
		}
	}

	public bool OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	public bool OnRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	public bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	protected void AddSPPersistedChildren(SPBackupRestoreObject self)
	{
		SPServiceProxyCollection serviceProxies = SPFarm.Local.ServiceProxies;
		foreach (SPServiceProxy item in serviceProxies)
		{
			if (!(item.Id != item.ParentId))
			{
				continue;
			}
			SPIisWebServiceProxy sPIisWebServiceProxy = item as SPIisWebServiceProxy;
			if (null != sPIisWebServiceProxy)
			{
				foreach (SPServiceApplicationProxy applicationProxy in sPIisWebServiceProxy.ApplicationProxies)
				{
					SPIisWebServiceApplicationProxy sPIisWebServiceApplicationProxy = applicationProxy as SPIisWebServiceApplicationProxy;
					if (null != sPIisWebServiceApplicationProxy && sPIisWebServiceApplicationProxy.BackupBehavior.SupportsBackupRestore)
					{
						SPBackupRestoreSharedServices.CallChildAddBackupObject(applicationProxy, self);
					}
				}
				continue;
			}
			SPServiceProxy sPServiceProxy = item as SPServiceProxy;
			if (!(null != sPServiceProxy))
			{
				continue;
			}
			foreach (SPServiceApplicationProxy applicationProxy2 in sPServiceProxy.ApplicationProxies)
			{
				SPBackupRestoreSharedServices.CallChildAddBackupObject(applicationProxy2, self);
			}
		}
	}
}

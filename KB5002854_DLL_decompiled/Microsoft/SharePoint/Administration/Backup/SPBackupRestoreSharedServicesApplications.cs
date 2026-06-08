using System;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPBackupRestoreSharedServicesApplications : SPPersistedUpgradableObject, IBackupRestore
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

	public override string TypeName => SPResource.GetString("SharedServicesApplicationsTypeName");

	public SPBackupRestoreSharedServicesApplications()
	{
	}

	public SPBackupRestoreSharedServicesApplications(SPPersistedObject parent)
		: base(SPResource.GetString("SharedServicesApplicationsTypeName"), parent)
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
		SPServiceCollection services = SPFarm.Local.Services;
		foreach (SPService item in services)
		{
			if (!(item.Id != item.ParentId))
			{
				continue;
			}
			SPIisWebService sPIisWebService = item as SPIisWebService;
			if (null != sPIisWebService)
			{
				foreach (SPServiceApplication application in sPIisWebService.Applications)
				{
					SPIisWebServiceApplication sPIisWebServiceApplication = application as SPIisWebServiceApplication;
					if (null != sPIisWebServiceApplication && sPIisWebServiceApplication.BackupBehavior.SupportsBackupRestore)
					{
						SPBackupRestoreSharedServices.CallChildAddBackupObject(application, self);
					}
				}
				continue;
			}
			SPService sPService = item as SPService;
			if (!(null != sPService))
			{
				continue;
			}
			foreach (SPServiceApplication application2 in sPService.Applications)
			{
				SPBackupRestoreSharedServices.CallChildAddBackupObject(application2, self);
			}
		}
	}
}

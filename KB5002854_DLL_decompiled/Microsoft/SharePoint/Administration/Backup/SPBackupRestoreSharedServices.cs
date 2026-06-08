using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPBackupRestoreSharedServices : SPPersistedUpgradableObject, IBackupRestore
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

	public override string TypeName => SPResource.GetString("SharedServicesTypeName");

	public SPBackupRestoreSharedServices()
	{
	}

	public SPBackupRestoreSharedServices(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	public SPBackupRestoreSharedServices(SPPersistedObject parent)
		: this(SPResource.GetString("SharedServicesTypeName"), parent)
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
		IBackupRestore backupRestore = new SPBackupRestoreSharedServicesApplications(this);
		backupRestore.AddBackupObjects(sPBackupRestoreObject);
		IBackupRestore backupRestore2 = new SPBackupRestoreSharedServicesProxies(this);
		backupRestore2.AddBackupObjects(sPBackupRestoreObject);
		if (sPBackupRestoreObject.Children != null && sPBackupRestoreObject.Children.Count > 0)
		{
			parent.AddChild(sPBackupRestoreObject);
			sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SharedServicesDescription"));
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

	internal static void CallChildAddBackupObject(object o, SPBackupRestoreObject self)
	{
		try
		{
			if (o is IBackupRestore backupRestore)
			{
				backupRestore.AddBackupObjects(self);
			}
		}
		catch (Exception ex)
		{
			string output = ex.Message + Environment.NewLine + ex.StackTrace;
			ULS.SendTraceTag(1718892129u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, output);
		}
	}
}

using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class BRSearchComponent : SPPersistedObject, IBackupRestore
{
	[Persisted]
	protected string serverName;

	[Persisted]
	protected string indexLocation;

	public string ServerName => serverName;

	public string IndexLocation => indexLocation;

	bool IBackupRestore.CanSelectForBackup
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired => 0uL;

	bool IBackupRestore.CanSelectForRestore
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	bool IBackupRestore.CanRenameOnRestore => true;

	public BRSearchComponent()
	{
	}

	public BRSearchComponent(string name, SPPersistedObject parent, string serverName, string indexLocation)
		: base(name, parent)
	{
		this.serverName = serverName;
		this.indexLocation = indexLocation;
	}

	public abstract void AddBackupObjects(SPBackupRestoreObject parent);

	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
	{
		((SPBackupRestoreInformation)args).SetParameter("SPServer", (object)serverName);
		((SPBackupRestoreInformation)args).SetParameter("SPLocation", (object)indexLocation);
		return true;
	}

	public virtual bool OnBackup(object sender, SPBackupInformation args)
	{
		if (SearchServiceApplication.HasFailures(((SPBackupRestoreInformation)args).Parent.Parent.Information))
		{
			if (!((SPBackupRestoreInformation)args).IsFailure)
			{
				((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted);
			}
			return false;
		}
		return true;
	}

	public virtual bool OnBackupComplete(object sender, SPBackupInformation args)
	{
		if (SearchServiceApplication.HasFailures(((SPBackupRestoreInformation)args).Parent.Parent.Information))
		{
			if (!((SPBackupRestoreInformation)args).IsFailure)
			{
				((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted);
			}
			return false;
		}
		return true;
	}

	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	public virtual bool OnRestore(object sender, SPRestoreInformation args)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)args.RestoreMethod == 2)
		{
			serverName = ((SPBackupRestoreInformation)args).GetParameter("SPNewServer");
			indexLocation = ((SPBackupRestoreInformation)args).GetParameter("SPNewLocation");
		}
		else
		{
			serverName = ((SPBackupRestoreInformation)args).GetParameter("SPServer");
			indexLocation = ((SPBackupRestoreInformation)args).GetParameter("SPLocation");
		}
		return true;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}

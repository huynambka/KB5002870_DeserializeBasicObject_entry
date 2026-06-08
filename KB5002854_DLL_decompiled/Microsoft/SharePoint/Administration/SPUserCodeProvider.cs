using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPUserCodeProvider : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
{
	private Guid providerId;

	public Guid ProviderId
	{
		get
		{
			if (providerId == Guid.Empty)
			{
				providerId = GetType().GUID;
			}
			return providerId;
		}
	}

	protected abstract bool CanSelectForBackupRestore { get; }

	public ulong DiskSizeRequired => 0uL;

	public bool CanSelectForBackup
	{
		get
		{
			return CanSelectForBackupRestore;
		}
		set
		{
		}
	}

	public bool CanRenameOnRestore => false;

	public bool CanSelectForRestore
	{
		get
		{
			return CanSelectForBackupRestore;
		}
		set
		{
		}
	}

	public bool CanBackupRestoreAsConfiguration => true;

	protected SPUserCodeProvider()
	{
	}

	protected SPUserCodeProvider(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	public bool OnPrepareBackup(object sender, SPBackupInformation info)
	{
		Verify.ArgumentNotNullTag(1717908849u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		return true;
	}

	public bool OnBackup(object sender, SPBackupInformation info)
	{
		Verify.ArgumentNotNullTag(1717908850u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		info.CurrentProgress = 50;
		return true;
	}

	public bool OnBackupComplete(object sender, SPBackupInformation info)
	{
		Verify.ArgumentNotNullTag(1717908851u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		info.CurrentProgress = 100;
		return true;
	}

	public bool OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	public virtual bool OnRestore(object sender, SPRestoreInformation info)
	{
		Verify.ArgumentNotNullTag(1717908852u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		info.CurrentProgress = 50;
		return true;
	}

	public bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		Verify.ArgumentNotNullTag(1717908853u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		info.CurrentProgress = 100;
		return true;
	}

	protected virtual void OnAddBackupObjects(SPBackupRestoreObject self)
	{
	}

	public void AddBackupObjects(SPBackupRestoreObject parent)
	{
		Verify.ArgumentNotNullTag(1717908854u, ULSCat.msoulscat_WSS_UserCode, parent, "parent");
		SPBackupRestoreObject self = parent.AddChild(this);
		OnAddBackupObjects(self);
	}
}

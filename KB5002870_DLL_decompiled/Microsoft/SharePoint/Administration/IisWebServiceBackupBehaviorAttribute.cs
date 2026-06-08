using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class IisWebServiceBackupBehaviorAttribute : Attribute
{
	private bool m_SupportsBackupRestore;

	private bool m_CanSelectForBackup;

	private bool m_CanSelectForRestore;

	public virtual bool CanSelectForBackup
	{
		get
		{
			return m_CanSelectForBackup;
		}
		set
		{
			m_CanSelectForBackup = value;
		}
	}

	public virtual ulong DiskSizeRequired => 0uL;

	public virtual bool CanSelectForRestore
	{
		get
		{
			return m_CanSelectForRestore;
		}
		set
		{
			m_CanSelectForRestore = value;
		}
	}

	public virtual bool CanRenameOnRestore => true;

	internal bool SupportsBackupRestore => m_SupportsBackupRestore;

	internal IisWebServiceBackupBehaviorAttribute(bool initialFlagValue)
	{
		m_CanSelectForBackup = true;
		m_CanSelectForRestore = true;
		m_SupportsBackupRestore = initialFlagValue;
	}

	public virtual bool OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	public virtual bool OnPrepareBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	public virtual bool OnBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	public virtual bool OnBackupComplete(object sender, SPBackupInformation args)
	{
		return true;
	}

	public virtual void AddChildObjects(SPBackupRestoreObject self)
	{
	}

	public virtual bool OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	public virtual bool OnRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	public virtual bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}

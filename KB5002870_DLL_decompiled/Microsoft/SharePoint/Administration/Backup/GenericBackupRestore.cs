using System;

namespace Microsoft.SharePoint.Administration.Backup;

internal sealed class GenericBackupRestore : IBackupRestore
{
	private Guid m_Id;

	private string m_Name;

	private string m_ErrorMessage;

	public Guid Id
	{
		get
		{
			return m_Id;
		}
		set
		{
			m_Id = value;
		}
	}

	public string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return m_ErrorMessage;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			m_ErrorMessage = value;
		}
	}

	public ulong DiskSizeRequired => 0uL;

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

	public GenericBackupRestore(string errorMessage)
	{
		ErrorMessage = errorMessage;
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	public bool OnPrepareBackup(object sender, SPBackupInformation info)
	{
		return false;
	}

	public bool OnBackup(object sender, SPBackupInformation info)
	{
		return false;
	}

	public bool OnBackupComplete(object sender, SPBackupInformation info)
	{
		return false;
	}

	public bool OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	public bool OnRestore(object sender, SPRestoreInformation info)
	{
		return false;
	}

	public bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		return false;
	}

	public void AddBackupObjects(SPBackupRestoreObject parent)
	{
		throw new SPException();
	}

	internal void RegisterErrorMessage(SPBackupRestoreInformation info)
	{
		info.FailureMessage = ErrorMessage;
	}
}

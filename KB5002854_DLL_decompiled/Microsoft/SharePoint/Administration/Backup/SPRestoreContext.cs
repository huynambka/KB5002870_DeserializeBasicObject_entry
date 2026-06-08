using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPRestoreContext
{
	private SPBackupRestorePhaseType m_BackupRestorePhase = SPBackupRestorePhaseType.NotStarted;

	public static SPRestoreContext Current
	{
		get
		{
			SPRestoreContext sPRestoreContext = SPThreadContext.GetWithoutCreating<SPRestoreContext>();
			if (sPRestoreContext == null)
			{
				sPRestoreContext = new SPRestoreContext();
				SPThreadContext.Set(sPRestoreContext);
			}
			return sPRestoreContext;
		}
	}

	public bool IsRunning
	{
		get
		{
			if (m_BackupRestorePhase != SPBackupRestorePhaseType.OnPreRestore && m_BackupRestorePhase != SPBackupRestorePhaseType.OnRestore)
			{
				return m_BackupRestorePhase == SPBackupRestorePhaseType.OnPostRestore;
			}
			return true;
		}
	}

	public SPBackupRestorePhaseType Phase
	{
		get
		{
			return m_BackupRestorePhase;
		}
		internal set
		{
			m_BackupRestorePhase = value;
		}
	}

	private SPRestoreContext()
	{
	}
}

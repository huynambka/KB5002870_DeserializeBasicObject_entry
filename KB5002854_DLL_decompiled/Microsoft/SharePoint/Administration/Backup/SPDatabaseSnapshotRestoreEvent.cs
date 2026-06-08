using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDatabaseSnapshotRestoreEvent
{
	private SPDatabaseSnapshot m_Snapshot;

	public SPDatabaseSnapshot Snapshot => m_Snapshot;

	internal SPDatabaseSnapshotRestoreEvent(SPDatabaseSnapshot snapshot)
	{
		m_Snapshot = snapshot;
	}
}

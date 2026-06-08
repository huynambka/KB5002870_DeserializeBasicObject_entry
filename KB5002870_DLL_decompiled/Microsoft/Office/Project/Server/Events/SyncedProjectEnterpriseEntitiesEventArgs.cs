using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class SyncedProjectEnterpriseEntitiesEventArgs : PostEventArgs
{
	private Guid _projectUid;

	public Guid ProjectUid => _projectUid;

	protected SyncedProjectEnterpriseEntitiesEventArgs()
	{
	}

	public SyncedProjectEnterpriseEntitiesEventArgs(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}

using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class SyncingProjectEnterpriseEntitiesEventArgs : PreEventArgs
{
	private Guid _projectUid;

	public Guid ProjectUid => _projectUid;

	protected SyncingProjectEnterpriseEntitiesEventArgs()
	{
	}

	public SyncingProjectEnterpriseEntitiesEventArgs(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}

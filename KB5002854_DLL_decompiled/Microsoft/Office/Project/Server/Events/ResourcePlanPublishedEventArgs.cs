using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourcePlanPublishedEventArgs : PostEventArgs
{
	private Guid _projectUid;

	public Guid ProjectUid => _projectUid;

	protected ResourcePlanPublishedEventArgs()
	{
	}

	public ResourcePlanPublishedEventArgs(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}

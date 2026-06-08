using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourcePlanPublishingEventArgs : PreEventArgs
{
	private Guid _projectUid;

	public Guid ProjectUid => _projectUid;

	protected ResourcePlanPublishingEventArgs()
	{
	}

	public ResourcePlanPublishingEventArgs(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}

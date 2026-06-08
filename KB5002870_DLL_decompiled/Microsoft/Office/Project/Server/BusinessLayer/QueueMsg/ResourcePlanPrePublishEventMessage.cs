using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ResourcePlanPrePublishEventMessage
{
	private Guid _projectUid;

	public Guid projectUid => _projectUid;

	public ResourcePlanPrePublishEventMessage(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}

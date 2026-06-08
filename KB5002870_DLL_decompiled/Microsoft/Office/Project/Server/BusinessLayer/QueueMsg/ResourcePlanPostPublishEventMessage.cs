using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ResourcePlanPostPublishEventMessage
{
	private Guid _projectUid;

	public Guid projectUid => _projectUid;

	public ResourcePlanPostPublishEventMessage(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}

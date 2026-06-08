using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ResourcePlanDeleteMessage
{
	private Guid _projectUid;

	public Guid projectUid => _projectUid;

	public ResourcePlanDeleteMessage(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}

using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ResourcePlanCheckInMessage
{
	private Guid _projectUid;

	private bool _force;

	public Guid projectUid => _projectUid;

	public bool force => _force;

	public ResourcePlanCheckInMessage(Guid projectUid, bool force)
	{
		_projectUid = projectUid;
		_force = force;
	}
}

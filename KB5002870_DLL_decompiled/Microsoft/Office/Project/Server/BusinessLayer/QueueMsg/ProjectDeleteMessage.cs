using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectDeleteMessage
{
	private Guid _projectUid;

	public Guid projectUid => _projectUid;

	public ProjectDeleteMessage(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}

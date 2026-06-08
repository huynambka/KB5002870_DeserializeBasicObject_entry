using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectDeleteFromMessage
{
	private Guid _projectUid;

	private Guid[] _projectEntityIDs;

	public Guid projectUid => _projectUid;

	public Guid[] ProjectEntityIDs => _projectEntityIDs;

	public ProjectDeleteFromMessage(Guid projectUid, Guid[] projectEntityIDs)
	{
		_projectEntityIDs = projectEntityIDs;
		_projectUid = projectUid;
	}
}

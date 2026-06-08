using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectProposalPublish
{
	private Guid _projectUid;

	private Guid _jobUid;

	public Guid ProjectUid => _projectUid;

	public Guid JobUid => _jobUid;

	public ProjectProposalPublish(Guid projectUid, Guid jobUid)
	{
		_projectUid = projectUid;
		_jobUid = jobUid;
	}
}

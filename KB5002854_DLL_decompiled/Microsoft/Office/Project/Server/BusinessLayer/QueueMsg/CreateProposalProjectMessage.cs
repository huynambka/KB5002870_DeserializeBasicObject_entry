using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class CreateProposalProjectMessage
{
	private ProjectDataSet _projectDataSet;

	private Guid _projectUid;

	private Guid _jobUid;

	public ProjectDataSet ProjectDataSet => _projectDataSet;

	public Guid projectUid => _projectUid;

	public Guid jobUid => _jobUid;

	public CreateProposalProjectMessage(ProjectDataSet projectDataSet, Guid projectUid, Guid jobUid)
	{
		_projectDataSet = projectDataSet;
		_projectUid = projectUid;
		_jobUid = jobUid;
	}
}

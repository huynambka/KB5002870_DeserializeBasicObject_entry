using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectUpdateTeamMessage
{
	private Guid _projectUid;

	private ProjectTeamDataSet _projectTeamDataSet;

	public Guid projectUid => _projectUid;

	public ProjectTeamDataSet ProjectTeamDataSet => _projectTeamDataSet;

	public ProjectUpdateTeamMessage(Guid projectUid, ProjectTeamDataSet projectTeamDataSet)
	{
		_projectUid = projectUid;
		_projectTeamDataSet = projectTeamDataSet;
	}
}

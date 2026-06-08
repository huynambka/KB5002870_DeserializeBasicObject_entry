using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectUpdateTeamWithPCSMessage : ProjectUpdateTeamMessage
{
	public Guid SessionUid { get; private set; }

	public ProjectUpdateTeamWithPCSMessage(Guid projectUid, Guid sessionUid, ProjectTeamDataSet projectTeamDataSet)
		: base(projectUid, projectTeamDataSet)
	{
		SessionUid = sessionUid;
	}
}

using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectUpdateWithPCSMessage : ProjectUpdateMessage
{
	public Guid SessionUid { get; private set; }

	public ProjectUpdateWithPCSMessage(ProjectDataSet projectDataSet, Guid projectUid, Guid sessionUid, ProjectMain.SSPCalcMode calcMode)
		: base(projectDataSet, projectUid, calcMode)
	{
		SessionUid = sessionUid;
	}
}

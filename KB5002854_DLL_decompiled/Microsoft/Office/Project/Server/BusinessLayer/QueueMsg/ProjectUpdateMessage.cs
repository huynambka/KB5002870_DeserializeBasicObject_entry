using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectUpdateMessage
{
	public ProjectDataSet ProjectDataSet { get; private set; }

	public Guid ProjectUid { get; private set; }

	public ProjectMain.SSPCalcMode CalcMode { get; private set; }

	public ProjectUpdateMessage(ProjectDataSet projectDataSet, Guid projectUid, ProjectMain.SSPCalcMode calcMode)
	{
		ProjectDataSet = projectDataSet;
		ProjectUid = projectUid;
		CalcMode = calcMode;
	}
}

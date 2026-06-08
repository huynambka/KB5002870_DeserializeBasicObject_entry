using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectUpdate2Message
{
	public ProjectDataSet ProjectDataSet { get; private set; }

	public Guid ProjectUid { get; private set; }

	public Guid SessionUid { get; private set; }

	public ProjectUpdate2Message(ProjectDataSet projectDataSet, Guid projectUid, Guid sessionUid)
	{
		ProjectDataSet = projectDataSet;
		ProjectUid = projectUid;
		SessionUid = sessionUid;
	}
}

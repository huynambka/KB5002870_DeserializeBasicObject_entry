using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class SynchronizeTaskListInManagedModeMessage
{
	public Guid ProjectUid { get; set; }

	public SynchronizeTaskListInManagedModeMessage(Guid projectUid)
	{
		ProjectUid = projectUid;
	}
}

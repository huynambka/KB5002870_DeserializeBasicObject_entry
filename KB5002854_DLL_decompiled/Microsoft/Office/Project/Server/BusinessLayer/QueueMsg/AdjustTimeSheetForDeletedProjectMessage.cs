using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class AdjustTimeSheetForDeletedProjectMessage
{
	public Guid DeletedProjectUid { get; set; }

	public AdjustTimeSheetForDeletedProjectMessage(Guid projectUid)
	{
		DeletedProjectUid = projectUid;
	}
}

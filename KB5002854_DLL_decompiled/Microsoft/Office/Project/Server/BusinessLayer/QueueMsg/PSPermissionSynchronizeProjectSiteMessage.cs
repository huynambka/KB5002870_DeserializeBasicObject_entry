using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class PSPermissionSynchronizeProjectSiteMessage
{
	public Guid DeltaStateUid { get; private set; }

	public Guid ProjUid { get; private set; }

	public bool DeltaIsCompleteNewState { get; private set; }

	internal PSPermissionSynchronizeProjectSiteMessage(Guid deltaStateUid, Guid projUid, bool deltaIsCompleteNewState)
	{
		DeltaStateUid = deltaStateUid;
		ProjUid = projUid;
		DeltaIsCompleteNewState = deltaIsCompleteNewState;
	}
}

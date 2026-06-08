using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class PSPermissionSynchronizePWASiteMessage
{
	public Guid DeltaStateUid { get; private set; }

	public bool DeltaIsCompleteNewState { get; private set; }

	internal PSPermissionSynchronizePWASiteMessage(Guid deltaStateUid, bool deltaIsCompleteNewState)
	{
		DeltaStateUid = deltaStateUid;
		DeltaIsCompleteNewState = deltaIsCompleteNewState;
	}
}

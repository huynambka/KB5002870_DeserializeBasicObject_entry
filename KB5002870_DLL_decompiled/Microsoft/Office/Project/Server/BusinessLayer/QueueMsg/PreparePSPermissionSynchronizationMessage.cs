using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class PreparePSPermissionSynchronizationMessage
{
	public Guid GlobalPermissionBaselineStateUid { get; private set; }

	public Guid CategoryPermissionBaselineStateUid { get; private set; }

	public bool ShouldSyncPWA { get; private set; }

	public bool ShouldSyncProjectSites { get; private set; }

	internal PreparePSPermissionSynchronizationMessage(Guid globalPermissionBaselineStateUid, Guid categoryPermissionBaselineStateUid, bool shouldSyncPWA, bool shouldSyncProjectSites)
	{
		GlobalPermissionBaselineStateUid = globalPermissionBaselineStateUid;
		CategoryPermissionBaselineStateUid = categoryPermissionBaselineStateUid;
		ShouldSyncPWA = shouldSyncPWA;
		ShouldSyncProjectSites = shouldSyncProjectSites;
	}
}

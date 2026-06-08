using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class PreparePSProjectPermissionSynchronizationMessage
{
	public Guid CategoryPermissionBaselineStateUid { get; private set; }

	public bool ShouldSyncProjectSites { get; private set; }

	public Guid[] ProjectFilter { get; private set; }

	public int RevisionCounter { get; private set; }

	internal PreparePSProjectPermissionSynchronizationMessage(Guid categoryPermissionBaselineStateUid, bool shouldSyncProjectSites, Guid[] projectFilter, int revisionCounter)
	{
		CategoryPermissionBaselineStateUid = categoryPermissionBaselineStateUid;
		ShouldSyncProjectSites = shouldSyncProjectSites;
		ProjectFilter = projectFilter;
		RevisionCounter = revisionCounter;
	}
}

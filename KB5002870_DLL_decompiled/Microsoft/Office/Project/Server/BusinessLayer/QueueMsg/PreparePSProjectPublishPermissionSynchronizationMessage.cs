using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class PreparePSProjectPublishPermissionSynchronizationMessage
{
	public Guid CategoryPermissionBaselineStateUid { get; private set; }

	public Guid ProjectUid { get; private set; }

	public int RevisionCounter { get; private set; }

	internal PreparePSProjectPublishPermissionSynchronizationMessage(Guid categoryPermissionBaselineStateUid, Guid projectUid, int revisionCounter)
	{
		CategoryPermissionBaselineStateUid = categoryPermissionBaselineStateUid;
		ProjectUid = projectUid;
		RevisionCounter = revisionCounter;
	}
}

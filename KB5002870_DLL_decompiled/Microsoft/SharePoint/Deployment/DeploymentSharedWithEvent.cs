using System;

namespace Microsoft.SharePoint.Deployment;

internal class DeploymentSharedWithEvent
{
	public DeploymentSharedWithMember[] SharedWithMembers;

	public int SharedByPrincipalId;

	public int SharingInitiatorPrincipalId;

	public DateTime? SharedTime;
}

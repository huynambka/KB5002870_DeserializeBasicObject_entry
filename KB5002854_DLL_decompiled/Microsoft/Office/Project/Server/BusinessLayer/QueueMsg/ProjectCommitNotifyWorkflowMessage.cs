using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectCommitNotifyWorkflowMessage : WorkflowWithOAuthMessage
{
	internal ProjectCommitNotifyWorkflowMessage(Guid projectGuid, byte[] oauthToken)
		: base(projectGuid, oauthToken)
	{
	}
}

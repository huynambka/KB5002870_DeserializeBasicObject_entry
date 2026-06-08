using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class DeleteProjectWorkflowMessage : WorkflowWithOAuthMessage
{
	public DeleteProjectWorkflowMessage(Guid projUid, byte[] oauthToken)
		: base(projUid, oauthToken)
	{
	}
}

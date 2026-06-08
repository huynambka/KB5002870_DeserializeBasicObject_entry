using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class WorkflowStartWorkflowMessage : WorkflowWithOAuthMessage
{
	private Guid _enterpriseProjectTypeUid;

	public Guid EnterpriseProjectTypeUid => _enterpriseProjectTypeUid;

	public WorkflowStartWorkflowMessage(Guid projUid, byte[] oauthToken, Guid enterpriseProjTypeUid)
		: base(projUid, oauthToken)
	{
		_enterpriseProjectTypeUid = enterpriseProjTypeUid;
	}
}

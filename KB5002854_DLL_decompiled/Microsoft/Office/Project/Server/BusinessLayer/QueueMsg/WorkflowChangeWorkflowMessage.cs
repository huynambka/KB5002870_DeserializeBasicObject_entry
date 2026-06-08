using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class WorkflowChangeWorkflowMessage : WorkflowWithOAuthMessage
{
	private Guid _enterpriseProjectTypeUid;

	private bool _skipToCurrentStage;

	private Guid _stageUid;

	public Guid EnterpriseProjectTypeUid => _enterpriseProjectTypeUid;

	public bool SkipToCurrentStage => _skipToCurrentStage;

	public Guid StageUid => _stageUid;

	public WorkflowChangeWorkflowMessage(Guid projUid, byte[] oauthToken, Guid enterpriseProjectTypeUid, bool skipStage, Guid? stageUid)
		: base(projUid, oauthToken)
	{
		_skipToCurrentStage = skipStage;
		_enterpriseProjectTypeUid = enterpriseProjectTypeUid;
		_stageUid = stageUid.GetValueOrDefault();
	}
}

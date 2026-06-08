using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportWorkflowMetadataSyncMessage : ReportingBaseMessage
{
	private WorkflowMetadataSyncAction _action;

	public Guid ItemUID => m_itemUID;

	public WorkflowMetadataSyncAction Action => _action;

	public ReportWorkflowMetadataSyncMessage(Guid itemUID, WorkflowMetadataSyncAction action, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, itemUID, isPartOfRefresh)
	{
		_action = action;
	}

	public override string ToString()
	{
		string text;
		string text2;
		switch (Action)
		{
		case WorkflowMetadataSyncAction.AddOrUpdatePhase:
			text = "PhaseUID";
			text2 = "Add / Update";
			break;
		case WorkflowMetadataSyncAction.DeletePhase:
			text = "PhaseUID";
			text2 = "Delete";
			break;
		case WorkflowMetadataSyncAction.AddOrUpdateStage:
			text = "StageUID";
			text2 = "Add / Update";
			break;
		case WorkflowMetadataSyncAction.DeleteStage:
			text = "StageUID";
			text2 = "Delete";
			break;
		default:
			throw new ArgumentException($"Unexpected Action encountered: {Action}");
		}
		return string.Format("Workflow Metadata Sync ({0} = {1}, Action = {2}{3})", text, m_itemUID, text2, m_isPartOfRefresh ? ", Part of Refresh" : string.Empty);
	}
}

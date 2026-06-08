using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportWorkflowProjectDataSyncMessage : ReportingBaseMessage
{
	public Guid ProjectUID => m_itemUID;

	public ReportWorkflowProjectDataSyncMessage(Guid projectUID, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, projectUID, isPartOfRefresh)
	{
	}

	public override string ToString()
	{
		return string.Format("Workflow Information and Enterprise Project Type Sync (ProjectUID = {0}{1})", m_itemUID, m_isPartOfRefresh ? ", Part of Refresh" : string.Empty);
	}
}

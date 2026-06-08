using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportSummaryProjectPublishMessageEx : ReportingBaseMessage
{
	private bool FullSummaryPublish;

	public Guid ProjectUID => m_itemUID;

	public bool IsFull => FullSummaryPublish;

	public ReportSummaryProjectPublishMessageEx(Guid projectUID, bool fullSummaryPublish)
		: base(MessageAreaType.Epm, projectUID, isPartOfRefresh: false)
	{
		FullSummaryPublish = fullSummaryPublish;
	}

	public override string ToString()
	{
		return string.Format("Project UID = '{0}'.{1}", ProjectUID, IsFull ? "Full summary publish" : "Normal summary publish");
	}
}

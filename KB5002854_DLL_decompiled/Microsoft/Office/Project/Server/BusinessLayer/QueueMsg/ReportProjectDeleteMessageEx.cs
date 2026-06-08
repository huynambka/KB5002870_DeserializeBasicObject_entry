using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportProjectDeleteMessageEx : ReportingBaseMessage
{
	public Guid ProjectUID => m_itemUID;

	public ReportProjectDeleteMessageEx(Guid projectUID, bool isRefreshItem)
		: base(MessageAreaType.Epm, projectUID, isRefreshItem)
	{
	}

	public override string ToString()
	{
		return string.Concat("Project UID='", ProjectUID, "'");
	}
}

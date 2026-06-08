using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportProjectPublishMessageEx : ReportingBaseMessage
{
	private ReportingProjectPublishType PrjPublishType;

	public Guid ProjectUID => m_itemUID;

	public ReportingProjectPublishType ProjectPublishType => PrjPublishType;

	public ReportProjectPublishMessageEx(Guid projectUID, ReportingProjectPublishType projectPublishType, bool isRefreshItem)
		: base(MessageAreaType.Epm, projectUID, isRefreshItem)
	{
		PrjPublishType = projectPublishType;
	}

	public override string ToString()
	{
		return string.Concat("Project UID='", ProjectUID, "'. PublishType='", ProjectPublishType.ToString(), "'");
	}
}

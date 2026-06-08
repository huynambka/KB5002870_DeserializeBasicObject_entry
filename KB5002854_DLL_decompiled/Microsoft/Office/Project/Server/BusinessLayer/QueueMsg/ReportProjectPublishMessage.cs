using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportProjectPublishMessage
{
	private Guid m_projectUID;

	private ReportingProjectPublishType m_projectPublishType;

	public Guid ProjectUID => m_projectUID;

	public ReportingProjectPublishType ProjectPublishType => m_projectPublishType;

	public ReportProjectPublishMessage(Guid projectUID, ReportingProjectPublishType projectPublishType)
	{
		m_projectUID = projectUID;
		m_projectPublishType = projectPublishType;
	}

	public override string ToString()
	{
		return string.Concat("Project UID='", ProjectUID, "'. PublishType='", ProjectPublishType.ToString(), "'");
	}
}

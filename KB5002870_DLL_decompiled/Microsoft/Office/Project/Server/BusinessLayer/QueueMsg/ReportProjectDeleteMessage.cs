using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportProjectDeleteMessage
{
	private Guid m_projectUID;

	public Guid ProjectUID => m_projectUID;

	public ReportProjectDeleteMessage(Guid projectUID)
	{
		m_projectUID = projectUID;
	}

	public override string ToString()
	{
		return string.Concat("Project UID='", ProjectUID, "'");
	}
}

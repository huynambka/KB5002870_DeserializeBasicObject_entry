using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportResourceSyncMessage
{
	private Guid m_resourceUid;

	private ReportingChangeType m_changeType;

	private ReportingResourceChangeType m_resourceChangeType;

	public Guid ResourceUid => m_resourceUid;

	public ReportingChangeType ChangeType => m_changeType;

	public ReportingResourceChangeType ResourceChangeType => m_resourceChangeType;

	public ReportResourceSyncMessage(Guid resourceUid, ReportingResourceChangeType resourceChangeType, ReportingChangeType changeType)
	{
		m_resourceUid = resourceUid;
		m_changeType = changeType;
		m_resourceChangeType = resourceChangeType;
	}

	public override string ToString()
	{
		return string.Concat("Resource UID: '", m_resourceUid.ToString(string.Empty, CultureInfo.InvariantCulture), "'. ChangeType='", ChangeType, "'. ResourceChangeType='", ResourceChangeType, "'");
	}
}

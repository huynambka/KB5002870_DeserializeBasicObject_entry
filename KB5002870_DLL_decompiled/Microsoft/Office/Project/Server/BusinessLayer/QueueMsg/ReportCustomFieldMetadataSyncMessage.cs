using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportCustomFieldMetadataSyncMessage
{
	private Guid m_customFieldTypeUid;

	private ReportingChangeType m_changeType;

	public Guid CustomFieldTypeUid => m_customFieldTypeUid;

	public ReportingChangeType ChangeType => m_changeType;

	public ReportCustomFieldMetadataSyncMessage(Guid customFieldTypeUid, ReportingChangeType changeType)
	{
		m_customFieldTypeUid = customFieldTypeUid;
		m_changeType = changeType;
	}

	public override string ToString()
	{
		return string.Concat("CustomFieldTypeUid='", CustomFieldTypeUid, "'. ChangeType='", ChangeType, "'");
	}
}

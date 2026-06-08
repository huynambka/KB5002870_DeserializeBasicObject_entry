using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportCustomFieldMetadataSyncMessageEx : ReportingBaseMessage
{
	private ReportingChangeType ChgType;

	public Guid CustomFieldTypeUID => m_itemUID;

	public ReportingChangeType ChangeType => ChgType;

	public ReportCustomFieldMetadataSyncMessageEx(Guid customFieldTypeUid, ReportingChangeType changeType, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, customFieldTypeUid, isPartOfRefresh)
	{
		ChgType = changeType;
	}

	public override string ToString()
	{
		return string.Concat("CustomFieldTypeUID='", CustomFieldTypeUID, "'. ChangeType='", ChangeType, "'");
	}
}

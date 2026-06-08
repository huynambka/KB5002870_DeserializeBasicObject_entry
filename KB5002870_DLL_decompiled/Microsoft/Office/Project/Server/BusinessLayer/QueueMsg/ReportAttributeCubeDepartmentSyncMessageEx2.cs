using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportAttributeCubeDepartmentSyncMessageEx2 : ReportingBaseMessage
{
	private Guid m_olapDatabaseUid;

	private Guid m_CustomFieldPropGuid;

	private Guid m_CorrelationID;

	public Guid CustomFieldPropUID => m_CustomFieldPropGuid;

	public Guid AttributeUID => m_itemUID;

	public Guid OlapDatabaseUid => m_olapDatabaseUid;

	public Guid CorrelationID => m_CorrelationID;

	public ReportAttributeCubeDepartmentSyncMessageEx2(Guid attributeUid, Guid olapDatabaseUid, Guid CustomFieldPropGuid, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, attributeUid, isPartOfRefresh)
	{
		m_olapDatabaseUid = olapDatabaseUid;
		m_CustomFieldPropGuid = CustomFieldPropGuid;
		m_CorrelationID = PSUtility.NewSequentialUid();
	}

	public override string ToString()
	{
		return string.Concat("AttributeUID='", AttributeUID, "'");
	}
}

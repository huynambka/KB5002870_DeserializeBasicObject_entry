using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportAttributeCubeSettingsSyncMessageEx2 : ReportingBaseMessage
{
	private Guid m_olapDatabaseUid;

	public Guid AttributeUID => m_itemUID;

	public Guid OlapDatabaseUid => m_olapDatabaseUid;

	public ReportAttributeCubeSettingsSyncMessageEx2(Guid attributeUid, Guid olapDatabaseUid, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, attributeUid, isPartOfRefresh)
	{
		m_olapDatabaseUid = olapDatabaseUid;
	}

	public override string ToString()
	{
		return string.Concat("AttributeUID='", AttributeUID, "'");
	}
}

using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportAttributeCubeSettingsSyncMessageEx : ReportingBaseMessage
{
	public Guid AttributeUID => m_itemUID;

	public ReportAttributeCubeSettingsSyncMessageEx(Guid attributeUid, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, attributeUid, isPartOfRefresh)
	{
	}

	public override string ToString()
	{
		return string.Concat("AttributeUID='", AttributeUID, "'");
	}
}

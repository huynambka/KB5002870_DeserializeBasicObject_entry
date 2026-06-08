using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportAttributeCubeSettingsSyncMessage
{
	private Guid m_attributeUid;

	public Guid AttributeUid => m_attributeUid;

	public ReportAttributeCubeSettingsSyncMessage(Guid attributeUid)
	{
		m_attributeUid = attributeUid;
	}

	public override string ToString()
	{
		return string.Concat("AttributeUid='", AttributeUid, "'");
	}
}

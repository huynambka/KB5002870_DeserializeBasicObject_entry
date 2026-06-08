using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal abstract class ReportingBaseMessage
{
	protected bool m_isPartOfRefresh;

	protected Guid m_itemUID;

	protected MessageAreaType m_messageArea;

	public bool IsRefreshItem => m_isPartOfRefresh;

	public MessageAreaType MessageArea => m_messageArea;

	protected ReportingBaseMessage(MessageAreaType messageArea, Guid itemUid, bool isPartOfRefresh)
	{
		m_messageArea = messageArea;
		m_isPartOfRefresh = isPartOfRefresh;
		m_itemUID = itemUid;
	}
}

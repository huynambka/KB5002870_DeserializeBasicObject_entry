using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportResourceSyncMessageEx : ReportingBaseMessage
{
	private ReportingResourceChangeType ResChangeType;

	private ReportingChangeType ChgType;

	public Guid ResourceUID => m_itemUID;

	public ReportingChangeType ChangeType => ChgType;

	public ReportingResourceChangeType ResourceChangeType => ResChangeType;

	public ReportResourceSyncMessageEx(Guid resourceUid, ReportingResourceChangeType resourceChangeType, ReportingChangeType changeType, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, resourceUid, isPartOfRefresh)
	{
		ChgType = changeType;
		ResChangeType = resourceChangeType;
	}

	public override string ToString()
	{
		return string.Concat("Resource UID: '", ResourceUID, "'. ChangeType='", ChangeType, "'. ResourceChangeType='", ResourceChangeType, "'");
	}
}

using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportLookupTableSyncMessageEx : ReportingBaseMessage
{
	private ReportingLookupTableChange LtChangeType;

	private ReportingChangeType ChgType;

	public Guid LookupTableUID => m_itemUID;

	public ReportingChangeType ChangeType => ChgType;

	public ReportingLookupTableChange LookupTableChangeType => LtChangeType;

	public ReportLookupTableSyncMessageEx(Guid lookupTableUID, ReportingChangeType changeType, ReportingLookupTableChange lookupTableChangeType, bool isRefreshItem)
		: base(MessageAreaType.Epm, lookupTableUID, isRefreshItem)
	{
		ChgType = changeType;
		LtChangeType = lookupTableChangeType;
	}

	public override string ToString()
	{
		return string.Concat("LookupTableUID='", LookupTableUID, "'. ChangeType='", ChangeType, "'. LookupTableChangeType='", LookupTableChangeType, "'");
	}
}

using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportLookupTableSyncMessage
{
	private Guid m_lookupTableUID;

	private ReportingChangeType m_changeType;

	private ReportingLookupTableChange m_lookupTableChangeType;

	public Guid LookupTableUID => m_lookupTableUID;

	public ReportingChangeType ChangeType => m_changeType;

	public ReportingLookupTableChange LookupTableChangeType => m_lookupTableChangeType;

	public ReportLookupTableSyncMessage(Guid lookupTableUID, ReportingChangeType changeType, ReportingLookupTableChange lookupTableChangeType)
	{
		m_lookupTableUID = lookupTableUID;
		m_changeType = changeType;
		m_lookupTableChangeType = lookupTableChangeType;
	}

	public override string ToString()
	{
		return string.Concat("LookupTableUID='", LookupTableUID, "'. ChangeType='", ChangeType, "'. LookupTableChangeType='", LookupTableChangeType, "'");
	}
}

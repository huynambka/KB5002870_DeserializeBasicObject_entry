using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class WSSSyncMessageEx : ReportingBaseMessage
{
	private bool ForceFullSynchronization;

	private Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes SynchronizationType;

	public Guid ProjectUID => m_itemUID;

	public bool ForceFullSync
	{
		get
		{
			return ForceFullSynchronization;
		}
		set
		{
			ForceFullSynchronization = value;
		}
	}

	public Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes SyncType
	{
		get
		{
			return SynchronizationType;
		}
		set
		{
			SynchronizationType = value;
		}
	}

	public WSSSyncMessageEx(Guid projectUid, bool forceFullSync, Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes synchronizationType, bool isPartOfRefresh)
		: base(MessageAreaType.Wss, projectUid, isPartOfRefresh)
	{
		ForceFullSync = forceFullSync;
		SynchronizationType = synchronizationType;
	}

	public override string ToString()
	{
		return string.Concat("ProjectUID='", ProjectUID, "'. ForceFullSync='", ForceFullSync, "'. SynchronizationType='", SynchronizationType, "'");
	}
}

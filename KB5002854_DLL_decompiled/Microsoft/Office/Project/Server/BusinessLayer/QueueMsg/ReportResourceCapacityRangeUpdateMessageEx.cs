using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportResourceCapacityRangeUpdateMessageEx : ReportingBaseMessage
{
	private bool ForceFullSynchronization;

	private DateTime CurrentDate;

	public DateTime Today => CurrentDate;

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

	public ReportResourceCapacityRangeUpdateMessageEx(DateTime dtToday, bool forceFullSync, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, Guid.Empty, isPartOfRefresh)
	{
		CurrentDate = dtToday;
		ForceFullSync = forceFullSync;
	}

	public override string ToString()
	{
		return string.Concat("CrtDate='", Today, "'. ForceFullSync='", ForceFullSync, "'");
	}
}

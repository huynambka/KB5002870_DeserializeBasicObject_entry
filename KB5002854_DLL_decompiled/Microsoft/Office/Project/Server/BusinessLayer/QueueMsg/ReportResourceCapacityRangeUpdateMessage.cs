using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportResourceCapacityRangeUpdateMessage
{
	private DateTime m_dtToday;

	private bool m_forceFullSync;

	public DateTime Today => m_dtToday;

	public bool ForceFullSync => m_forceFullSync;

	public ReportResourceCapacityRangeUpdateMessage(DateTime dtToday, bool forceFullSync)
	{
		m_dtToday = dtToday;
		m_forceFullSync = forceFullSync;
	}

	public override string ToString()
	{
		return string.Concat("CrtDate='", Today, "'. ForceFullSync='", ForceFullSync, "'");
	}
}

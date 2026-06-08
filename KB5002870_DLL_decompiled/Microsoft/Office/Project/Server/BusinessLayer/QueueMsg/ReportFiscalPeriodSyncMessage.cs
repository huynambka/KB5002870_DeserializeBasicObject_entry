using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportFiscalPeriodSyncMessage
{
	private ReportingChangeType m_changeType;

	private int[] m_iFiscalYears;

	public int[] FiscalYears => m_iFiscalYears;

	public ReportingChangeType ChangeType => m_changeType;

	public ReportFiscalPeriodSyncMessage(ReportingChangeType changeType, int[] iFiscalYears)
	{
		m_changeType = changeType;
		m_iFiscalYears = iFiscalYears;
	}

	public ReportFiscalPeriodSyncMessage(ReportingChangeType changeType)
	{
		m_changeType = changeType;
	}

	public override string ToString()
	{
		if (m_iFiscalYears != null)
		{
			return string.Concat("Number of years='", FiscalYears.Length, "'. ChangeType='", ChangeType, "'");
		}
		return string.Concat("ChangeType='", ChangeType, "'");
	}
}

using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportFiscalPeriodSyncMessageEx : ReportingBaseMessage
{
	private ReportingChangeType ChgType;

	private int[] FiscalYearsArray;

	public int[] FiscalYears => FiscalYearsArray;

	public ReportingChangeType ChangeType => ChgType;

	public ReportFiscalPeriodSyncMessageEx(ReportingChangeType changeType, int[] fiscalYearsArray, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, Guid.Empty, isPartOfRefresh)
	{
		ChgType = changeType;
		FiscalYearsArray = fiscalYearsArray;
	}

	public ReportFiscalPeriodSyncMessageEx(ReportingChangeType changeType, bool isPartOfRefresh)
		: this(changeType, null, isPartOfRefresh)
	{
	}

	public override string ToString()
	{
		return string.Concat((FiscalYearsArray != null) ? $"Number of years='{FiscalYears.Length}'. " : "", "ChangeType='", ChangeType, "'");
	}
}

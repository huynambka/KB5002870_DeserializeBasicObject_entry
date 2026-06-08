using System;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostFiscalPeriodDeletedEventArgs : PostEventArgs
{
	private int[] m_fiscalYearArray;

	public int[] FiscalYearArray => m_fiscalYearArray;

	protected ReportingPostFiscalPeriodDeletedEventArgs()
	{
	}

	public ReportingPostFiscalPeriodDeletedEventArgs(int[] fiscalYearArray)
	{
		m_fiscalYearArray = fiscalYearArray;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Fiscal year array count = {0}", new object[1] { m_fiscalYearArray.Length });
		for (int i = 0; i < m_fiscalYearArray.Length; i++)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " {0}", new object[1] { m_fiscalYearArray[i] });
		}
		return stringBuilder.ToString();
	}
}

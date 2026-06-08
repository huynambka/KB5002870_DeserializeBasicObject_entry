using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;

internal class SRATimephasedData
{
	private TimephasedValue[] m_tsTotalWork;

	private TimephasedValue[] m_tsActualWork;

	private string m_assignmentName;

	private bool m_isResourcePlan;

	public TimephasedValue[] timephasedTotalWork => m_tsTotalWork;

	public TimephasedValue[] timephasedActualWork => m_tsActualWork;

	public string assignmentName => m_assignmentName;

	public SRATimephasedData(string name, TimephasedValue[] total, TimephasedValue[] actual)
	{
		m_assignmentName = name;
		m_tsTotalWork = total;
		m_tsActualWork = actual;
	}

	public SRATimephasedData(TimephasedValue[] total)
	{
		m_isResourcePlan = true;
		m_assignmentName = "";
		m_tsTotalWork = total;
	}

	public bool IsValid()
	{
		if (m_tsTotalWork == null || m_tsTotalWork.Length == 0)
		{
			return false;
		}
		if (!m_isResourcePlan && string.IsNullOrEmpty(m_assignmentName))
		{
			return false;
		}
		return true;
	}
}

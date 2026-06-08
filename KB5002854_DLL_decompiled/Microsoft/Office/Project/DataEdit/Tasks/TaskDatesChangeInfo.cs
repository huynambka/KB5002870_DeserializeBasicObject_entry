using System;

namespace Microsoft.Office.Project.DataEdit.Tasks;

internal class TaskDatesChangeInfo
{
	private DateTime m_dtOldFreeformStart;

	private DateTime m_dtOldFreeformFinish;

	private bool m_fExtendAssignments;

	public DateTime dtOldFreeformStart
	{
		get
		{
			return m_dtOldFreeformStart;
		}
		set
		{
			m_dtOldFreeformStart = value;
		}
	}

	public DateTime dtOldFreeformFinish
	{
		get
		{
			return m_dtOldFreeformFinish;
		}
		set
		{
			m_dtOldFreeformFinish = value;
		}
	}

	public bool fExtendAssignments
	{
		get
		{
			return m_fExtendAssignments;
		}
		set
		{
			fExtendAssignments = value;
		}
	}

	public TaskDatesChangeInfo(DateTime dtOldFreeformStart, DateTime dtOldFreeformFinish, bool fExtendAssignments)
	{
		m_dtOldFreeformStart = dtOldFreeformStart;
		m_dtOldFreeformFinish = dtOldFreeformFinish;
		m_fExtendAssignments = fExtendAssignments;
	}
}

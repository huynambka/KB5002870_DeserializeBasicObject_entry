using System;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Calendars;

[Serializable]
internal class CalNode : ProjNode, ICloneable
{
	private BasicCalendar m_calInfo;

	private bool m_fIsBase;

	private bool m_fIsBaseline;

	private bool m_fIsResCal;

	private bool m_fHasResChanges;

	public bool fHasResChanges
	{
		get
		{
			return m_fHasResChanges;
		}
		set
		{
			m_fHasResChanges = value;
		}
	}

	public bool fIsResCal => m_fIsResCal;

	public bool fIsBaseline
	{
		get
		{
			return m_fIsBaseline;
		}
		set
		{
			m_fIsBaseline = value;
		}
	}

	public bool fIsBase => m_fIsBase;

	public Guid baseCalGuid
	{
		get
		{
			return calInfo.BaseCalendarGuid;
		}
		set
		{
			calInfo.BaseCalendarGuid = value;
		}
	}

	public BasicCalendar calInfo => m_calInfo;

	public string calendarName
	{
		get
		{
			return m_calInfo.Name;
		}
		set
		{
			if (string.Compare(value, m_calInfo.Name, StringComparison.Ordinal) != 0)
			{
				SetDirty(3, fset: true);
				m_calInfo.SetName(value, false, true);
			}
		}
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public CalNode Clone()
	{
		CalNode calNode = new CalNode(PSUtility.NewSequentialUid(), calInfo.Clone(), fIsBase);
		calNode.fIsBaseline = m_fIsBaseline;
		calNode.fHasResChanges = m_fHasResChanges;
		return calNode;
	}

	public CalNode(Guid guid, BasicCalendar calInfo, bool fIsBase)
		: base(4, guid, 6)
	{
		m_calInfo = calInfo;
		m_fIsBase = fIsBase;
		m_fIsResCal = !fIsBase;
	}

	public CalNode(ICalData data)
		: base(4, data.calGuid, 6)
	{
		m_calInfo = data.calInfo;
		m_fIsBase = data.fIsBase;
		m_fIsBaseline = data.fIsBaseline;
		m_fIsResCal = data.fIsResCal;
		m_fHasResChanges = data.fHasResChanges;
		SetDirtyAll(fset: false);
	}

	public void GetCalData(ICalData data)
	{
		data.calInfo = m_calInfo;
		data.fIsBase = m_fIsBase;
		data.fIsBaseline = m_fIsBaseline;
		data.fIsResCal = m_fIsResCal;
		data.fHasResChanges = m_fHasResChanges;
	}

	public ICalData GetCalData()
	{
		ICalData calData = new CalData();
		GetCalData(calData);
		return calData;
	}
}

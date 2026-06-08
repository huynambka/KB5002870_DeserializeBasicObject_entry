using System;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class CalendarRow : CalendarExternalData, ICalendar, ICloneable, ICalData
{
	private bool _fHasResChanges;

	private bool _fIsBase;

	private bool _fIsBaseline;

	private bool _fIsResCal;

	private bool _initializedForScheduling;

	public Guid baseCalGuid
	{
		get
		{
			return ((BasicCalendar)this).BaseCalendarGuid;
		}
		set
		{
			((BasicCalendar)this).BaseCalendarGuid = value;
		}
	}

	public string calendarName
	{
		get
		{
			return ((BasicCalendar)this).Name;
		}
		set
		{
			((BasicCalendar)this).SetName(value, _fIsResCal, _fIsResCal);
		}
	}

	public Guid calGuid
	{
		get
		{
			return ((CalendarExternalData)this).Guid;
		}
		set
		{
			((CalendarExternalData)this).Guid = value;
		}
	}

	public BasicCalendar calInfo
	{
		get
		{
			return (BasicCalendar)(object)this;
		}
		set
		{
			Reset(value);
		}
	}

	public bool fHasResChanges
	{
		get
		{
			return _fHasResChanges;
		}
		set
		{
			_fHasResChanges = value;
		}
	}

	public bool fIsBase
	{
		get
		{
			return _fIsBase;
		}
		set
		{
			_fIsBase = value;
		}
	}

	public bool fIsBaseline
	{
		get
		{
			return _fIsBaseline;
		}
		set
		{
			_fIsBaseline = value;
		}
	}

	public bool fIsResCal
	{
		get
		{
			return _fIsResCal;
		}
		set
		{
			_fIsResCal = value;
		}
	}

	public bool InitializedForScheduling
	{
		get
		{
			return _initializedForScheduling;
		}
		set
		{
			_initializedForScheduling = value;
		}
	}

	public CalendarRow(Guid calendarID)
		: base(calendarID, "")
	{
	}

	public CalendarRow(bool isBaseCalendar, bool isResourceCalendar, CalendarExternalData calendar)
		: base(calendar)
	{
		_fIsBase = isBaseCalendar;
		_fIsResCal = isResourceCalendar;
	}

	private void Reset(BasicCalendar calInfo)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		Guid guid = ((CalendarExternalData)this).Guid;
		CalendarExternalData val = new CalendarExternalData(PSUtility.NewSequentialUid(), calInfo);
		val.CopyTo((ICalendar)(object)this);
		((CalendarExternalData)this).Guid = guid;
	}

	ICalendar ICalendar.Clone()
	{
		return (ICalendar)(object)Clone();
	}

	public CalendarRow Clone()
	{
		return new CalendarRow(_fIsBase, _fIsResCal, (CalendarExternalData)(object)this);
	}
}

using System;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal class Calendar : ICalendarNodeConsistency
{
	private bool _isDirty;

	private Guid _guid;

	private BasicCalendar _calInfo;

	private string _calendarName;

	private Guid _baseCalGuid;

	private bool _fIsBase;

	private bool _fIsBaseline;

	private bool _fIsResCal;

	private bool _fHasResChanges;

	public bool IsDirty
	{
		get
		{
			return _isDirty;
		}
		set
		{
			_isDirty = value;
		}
	}

	public Guid guid
	{
		get
		{
			return _guid;
		}
		set
		{
			if (_guid != value)
			{
				_guid = value;
				_isDirty = true;
			}
		}
	}

	public BasicCalendar calInfo
	{
		get
		{
			return _calInfo;
		}
		set
		{
			if (_calInfo != value)
			{
				_calInfo = value;
				_isDirty = true;
			}
		}
	}

	public string calendarName
	{
		get
		{
			return _calendarName;
		}
		set
		{
			if (_calendarName != value)
			{
				_calendarName = value;
				_isDirty = true;
			}
		}
	}

	public Guid baseCalGuid
	{
		get
		{
			return _baseCalGuid;
		}
		set
		{
			if (_baseCalGuid != value)
			{
				_baseCalGuid = value;
				_isDirty = true;
			}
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
			if (_fIsBase != value)
			{
				_fIsBase = value;
				_isDirty = true;
			}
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
			if (_fIsBaseline != value)
			{
				_fIsBaseline = value;
				_isDirty = true;
			}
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
			if (_fIsResCal != value)
			{
				_fIsResCal = value;
				_isDirty = true;
			}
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
			if (_fHasResChanges != value)
			{
				_fHasResChanges = value;
				_isDirty = true;
			}
		}
	}
}

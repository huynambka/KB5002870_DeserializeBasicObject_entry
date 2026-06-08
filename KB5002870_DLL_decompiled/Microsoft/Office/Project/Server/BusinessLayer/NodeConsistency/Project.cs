using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal class Project : IProjectNodeConsistency
{
	private bool _isDirty;

	private Guid _guid;

	private DateTime _dtCurrent;

	private string _projName;

	private int _minsPerDay;

	private bool _fMoveActualIfLater;

	private bool _fMoveRemainingToStatus;

	private bool _fMoveRemainingIfEarlier;

	private bool _fMoveActualToStatus;

	private bool _fNewTasksAreManual;

	private short _taskType;

	private int _firstDayOfWeek;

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

	public DateTime dtCurrent
	{
		get
		{
			return _dtCurrent;
		}
		set
		{
			if (_dtCurrent != value)
			{
				_dtCurrent = value;
				_isDirty = true;
			}
		}
	}

	public string projName
	{
		get
		{
			return _projName;
		}
		set
		{
			if (_projName != value)
			{
				_projName = value;
				_isDirty = true;
			}
		}
	}

	public int minsPerDay
	{
		get
		{
			return _minsPerDay;
		}
		set
		{
			if (_minsPerDay != value)
			{
				_minsPerDay = value;
				_isDirty = true;
			}
		}
	}

	public bool fMoveActualIfLater
	{
		get
		{
			return _fMoveActualIfLater;
		}
		set
		{
			if (_fMoveActualIfLater != value)
			{
				_fMoveActualIfLater = value;
				_isDirty = true;
			}
		}
	}

	public bool fMoveRemainingToStatus
	{
		get
		{
			return _fMoveRemainingToStatus;
		}
		set
		{
			if (_fMoveRemainingToStatus != value)
			{
				_fMoveRemainingToStatus = value;
				_isDirty = true;
			}
		}
	}

	public bool fMoveRemainingIfEarlier
	{
		get
		{
			return _fMoveRemainingIfEarlier;
		}
		set
		{
			if (_fMoveRemainingIfEarlier != value)
			{
				_fMoveRemainingIfEarlier = value;
				_isDirty = true;
			}
		}
	}

	public bool fMoveActualToStatus
	{
		get
		{
			return _fMoveActualToStatus;
		}
		set
		{
			if (_fMoveActualToStatus != value)
			{
				_fMoveActualToStatus = value;
				_isDirty = true;
			}
		}
	}

	public bool fNewTasksAreManual
	{
		get
		{
			return _fNewTasksAreManual;
		}
		set
		{
			if (_fNewTasksAreManual != value)
			{
				_fNewTasksAreManual = value;
				_isDirty = true;
			}
		}
	}

	public short taskType
	{
		get
		{
			return _taskType;
		}
		set
		{
			if (_taskType != value)
			{
				_taskType = value;
				_isDirty = true;
			}
		}
	}

	public int firstDayOfWeek
	{
		get
		{
			return _firstDayOfWeek;
		}
		set
		{
			if (_firstDayOfWeek != value)
			{
				_firstDayOfWeek = value;
				_isDirty = true;
			}
		}
	}
}

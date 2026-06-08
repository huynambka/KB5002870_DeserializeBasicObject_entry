using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class ProjectRow : ProjectExternalData, IProject, ICloneable, IProjData, ICustomFieldData
{
	private string _currencySymbol;

	private int _currencyDigits;

	private int _currencyPosition;

	private string _currencyCode;

	private DateTime _dtCurrent;

	private short _durFormat;

	private bool _fEffortDriven;

	private bool _fNewTasksEstimated;

	private short _fixedCostAccrual;

	private int _minsPerDay;

	private int _minsPerWeek;

	private short _daysPerMonth;

	private DateTime _defaultStartTime;

	private DateTime _defaultFinishTime;

	private string _projName;

	private int _projType;

	private int _revisionCount;

	private int _revisionRank;

	private short _taskType;

	private short _wrkFormat;

	private int _trackingMode;

	private Guid _managerGuid;

	private bool _fNewTasksAreManual;

	private SchedulingDataAccess _data;

	private bool _isVisibilityMode;

	public string currencySymbol
	{
		get
		{
			return _currencySymbol;
		}
		set
		{
			_currencySymbol = value;
		}
	}

	public int currencyDigits
	{
		get
		{
			return _currencyDigits;
		}
		set
		{
			_currencyDigits = value;
		}
	}

	public int currencyPosition
	{
		get
		{
			return _currencyPosition;
		}
		set
		{
			_currencyPosition = value;
		}
	}

	public string currencyCode
	{
		get
		{
			return _currencyCode;
		}
		set
		{
			_currencyCode = value;
		}
	}

	public BasicCalendar defaultCalendar
	{
		get
		{
			return ((ProjectExternalData)this).DefaultCalendar;
		}
		set
		{
			((ProjectExternalData)this).DefaultCalendar = value;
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
			_dtCurrent = value;
		}
	}

	public DateTime dtFinish
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime finish = ((ProjectExternalData)this).Finish;
			return ((AbsDateTime)(ref finish)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((ProjectExternalData)this).Finish = new AbsDateTime(value);
		}
	}

	public DateTime dtStart
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime start = ((ProjectExternalData)this).Start;
			return ((AbsDateTime)(ref start)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((ProjectExternalData)this).Start = new AbsDateTime(value);
		}
	}

	public DateTime dtStatus
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime status = ((ProjectExternalData)this).Status;
			return ((AbsDateTime)(ref status)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((ProjectExternalData)this).Status = new AbsDateTime(value);
		}
	}

	public short durFormat
	{
		get
		{
			return _durFormat;
		}
		set
		{
			_durFormat = value;
		}
	}

	public bool fEffortDriven
	{
		get
		{
			return _fEffortDriven;
		}
		set
		{
			_fEffortDriven = value;
		}
	}

	public bool fNewTasksEstimated
	{
		get
		{
			return _fNewTasksEstimated;
		}
		set
		{
			_fNewTasksEstimated = value;
		}
	}

	public short fixedCostAccrual
	{
		get
		{
			return _fixedCostAccrual;
		}
		set
		{
			_fixedCostAccrual = value;
		}
	}

	public bool fEditableActualCosts
	{
		get
		{
			return ((ProjectExternalData)this).EditableActualCosts;
		}
		set
		{
			((ProjectExternalData)this).EditableActualCosts = value;
		}
	}

	public bool fMoveActualIfLater
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool fMoveActualToStatus
	{
		get
		{
			return false;
		}
		set
		{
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
			_fNewTasksAreManual = value;
		}
	}

	public bool isVisibilityMode
	{
		get
		{
			return _isVisibilityMode;
		}
		set
		{
			_isVisibilityMode = value;
		}
	}

	public bool fMoveRemainingIfEarlier
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool fMoveRemainingToStatus
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool fActualCostSpreadToStatus
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool fSchedFromStart
	{
		get
		{
			return ((ProjectExternalData)this).ScheduledFromStart;
		}
		set
		{
			((ProjectExternalData)this).ScheduledFromStart = value;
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
			_minsPerDay = value;
		}
	}

	public int minsPerWeek
	{
		get
		{
			return _minsPerWeek;
		}
		set
		{
			_minsPerWeek = value;
		}
	}

	public short daysPerMonth
	{
		get
		{
			return _daysPerMonth;
		}
		set
		{
			_daysPerMonth = value;
		}
	}

	public DateTime defaultStartTime
	{
		get
		{
			return _defaultStartTime;
		}
		set
		{
			_defaultStartTime = value;
		}
	}

	public DateTime defaultFinishTime
	{
		get
		{
			return _defaultFinishTime;
		}
		set
		{
			_defaultFinishTime = value;
		}
	}

	public Guid projCalendar
	{
		get
		{
			return ((ProjectExternalData)this).CalendarGuid;
		}
		set
		{
			((ProjectExternalData)this).CalendarGuid = value;
		}
	}

	public Guid baselineCalendar
	{
		get
		{
			return Guid.Empty;
		}
		set
		{
		}
	}

	public Guid projGuid
	{
		get
		{
			return ((ProjectExternalData)this).Guid;
		}
		set
		{
			((ProjectExternalData)this).Guid = value;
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
			_projName = value;
		}
	}

	public int projType
	{
		get
		{
			return _projType;
		}
		set
		{
			_projType = value;
		}
	}

	public int RevisionCount
	{
		get
		{
			return _revisionCount;
		}
		set
		{
			_revisionCount = value;
		}
	}

	public int RevisionRank
	{
		get
		{
			return _revisionRank;
		}
		set
		{
			_revisionRank = value;
		}
	}

	public bool tasksHonorConstraints
	{
		get
		{
			return ((ProjectExternalData)this).TasksHonorConstraints;
		}
		set
		{
			((ProjectExternalData)this).TasksHonorConstraints = value;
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
			_taskType = value;
		}
	}

	public short wrkFormat
	{
		get
		{
			return _wrkFormat;
		}
		set
		{
			_wrkFormat = value;
		}
	}

	public int trackingMode
	{
		get
		{
			return _trackingMode;
		}
		set
		{
			_trackingMode = value;
		}
	}

	public Guid managerGuid
	{
		get
		{
			return _managerGuid;
		}
		set
		{
			_managerGuid = value;
		}
	}

	public bool HasCustomFields => false;

	public int firstDayOfWeek { get; set; }

	public ProjectRow(SchedulingDataAccess data)
	{
		_data = data;
	}

	public object GetCustomFieldValue(Guid propertyID)
	{
		return _data.GetCustomFieldValue(((ProjectExternalData)this).Guid, propertyID);
	}

	public void SetCustomFieldValue(Guid propertyID, object value, bool multivalued)
	{
		_data.SetCustomFieldValue(((ProjectExternalData)this).Guid, propertyID, value, multivalued);
	}

	public void CopyCustomFieldValuesTo(Dictionary<Guid, object> table)
	{
		_data.GetProjectCustomFieldValues(((ProjectExternalData)this).Guid, table);
	}

	public void CopyCustomFieldNamesTo(Dictionary<Guid, string> table)
	{
	}

	public string GetCustomFieldName(Guid propertyID)
	{
		return _data.GetCustomFieldName(propertyID);
	}

	public void SetCustomFieldName(Guid propertyID, string propertyName)
	{
		_data.SetCustomFieldName(propertyID, propertyName);
	}
}

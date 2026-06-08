using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("TimesheetLineId")]
[EntitySet("TimesheetLines")]
public class TimesheetLine : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private decimal? _ActualOvertimeWorkBillable;

	private decimal? _ActualOvertimeWorkNonBillable;

	private decimal? _ActualWorkBillable;

	private decimal? _ActualWorkNonBillable;

	private Guid _AssignmentId;

	private DateTime? _CreatedDate;

	private decimal? _LastSavedWork;

	private int _LCID;

	private DateTime? _ModifiedDate;

	private DateTime _PeriodEndDate;

	private DateTime _PeriodStartDate;

	private decimal? _PlannedWork;

	private Guid _ProjectId;

	private string _ProjectName;

	private string _TaskHierarchy;

	private Guid _TaskId;

	private string _TaskName;

	private Guid? _TimesheetApproverResourceId;

	private string _TimesheetApproverResourceName;

	private string _TimesheetClassDescription;

	private Guid _TimesheetClassId;

	private string _TimesheetClassName;

	private byte _TimesheetClassType;

	private Guid _TimesheetId;

	private string _TimesheetLineComment;

	private Guid _TimesheetLineId;

	private string _TimesheetLineStatus;

	private byte? _TimesheetLineStatusId;

	private string _TimesheetName;

	private string _TimesheetOwner;

	private Guid _TimesheetOwnerId;

	private Guid _TimesheetPeriodId;

	private string _TimesheetPeriodName;

	private string _TimesheetPeriodStatus;

	private byte _TimesheetPeriodStatusId;

	private string _TimesheetStatus;

	private byte _TimesheetStatusId;

	private DataServiceCollection<TimesheetLineActualData> _Actuals = new DataServiceCollection<TimesheetLineActualData>((IEnumerable<TimesheetLineActualData>)null, (TrackingMode)0);

	private Resource _ApproverResource;

	private Timesheet _Timesheet;

	private TimesheetClass _TimesheetClass;

	public decimal? ActualOvertimeWorkBillable
	{
		get
		{
			return _ActualOvertimeWorkBillable;
		}
		set
		{
			_ActualOvertimeWorkBillable = value;
			OnPropertyChanged("ActualOvertimeWorkBillable");
		}
	}

	public decimal? ActualOvertimeWorkNonBillable
	{
		get
		{
			return _ActualOvertimeWorkNonBillable;
		}
		set
		{
			_ActualOvertimeWorkNonBillable = value;
			OnPropertyChanged("ActualOvertimeWorkNonBillable");
		}
	}

	public decimal? ActualWorkBillable
	{
		get
		{
			return _ActualWorkBillable;
		}
		set
		{
			_ActualWorkBillable = value;
			OnPropertyChanged("ActualWorkBillable");
		}
	}

	public decimal? ActualWorkNonBillable
	{
		get
		{
			return _ActualWorkNonBillable;
		}
		set
		{
			_ActualWorkNonBillable = value;
			OnPropertyChanged("ActualWorkNonBillable");
		}
	}

	public Guid AssignmentId
	{
		get
		{
			return _AssignmentId;
		}
		set
		{
			_AssignmentId = value;
			OnPropertyChanged("AssignmentId");
		}
	}

	public DateTime? CreatedDate
	{
		get
		{
			return _CreatedDate;
		}
		set
		{
			_CreatedDate = value;
			OnPropertyChanged("CreatedDate");
		}
	}

	public decimal? LastSavedWork
	{
		get
		{
			return _LastSavedWork;
		}
		set
		{
			_LastSavedWork = value;
			OnPropertyChanged("LastSavedWork");
		}
	}

	public int LCID
	{
		get
		{
			return _LCID;
		}
		set
		{
			_LCID = value;
			OnPropertyChanged("LCID");
		}
	}

	public DateTime? ModifiedDate
	{
		get
		{
			return _ModifiedDate;
		}
		set
		{
			_ModifiedDate = value;
			OnPropertyChanged("ModifiedDate");
		}
	}

	public DateTime PeriodEndDate
	{
		get
		{
			return _PeriodEndDate;
		}
		set
		{
			_PeriodEndDate = value;
			OnPropertyChanged("PeriodEndDate");
		}
	}

	public DateTime PeriodStartDate
	{
		get
		{
			return _PeriodStartDate;
		}
		set
		{
			_PeriodStartDate = value;
			OnPropertyChanged("PeriodStartDate");
		}
	}

	public decimal? PlannedWork
	{
		get
		{
			return _PlannedWork;
		}
		set
		{
			_PlannedWork = value;
			OnPropertyChanged("PlannedWork");
		}
	}

	public Guid ProjectId
	{
		get
		{
			return _ProjectId;
		}
		set
		{
			_ProjectId = value;
			OnPropertyChanged("ProjectId");
		}
	}

	public string ProjectName
	{
		get
		{
			return _ProjectName;
		}
		set
		{
			_ProjectName = value;
			OnPropertyChanged("ProjectName");
		}
	}

	public string TaskHierarchy
	{
		get
		{
			return _TaskHierarchy;
		}
		set
		{
			_TaskHierarchy = value;
			OnPropertyChanged("TaskHierarchy");
		}
	}

	public Guid TaskId
	{
		get
		{
			return _TaskId;
		}
		set
		{
			_TaskId = value;
			OnPropertyChanged("TaskId");
		}
	}

	public string TaskName
	{
		get
		{
			return _TaskName;
		}
		set
		{
			_TaskName = value;
			OnPropertyChanged("TaskName");
		}
	}

	public Guid? TimesheetApproverResourceId
	{
		get
		{
			return _TimesheetApproverResourceId;
		}
		set
		{
			_TimesheetApproverResourceId = value;
			OnPropertyChanged("TimesheetApproverResourceId");
		}
	}

	public string TimesheetApproverResourceName
	{
		get
		{
			return _TimesheetApproverResourceName;
		}
		set
		{
			_TimesheetApproverResourceName = value;
			OnPropertyChanged("TimesheetApproverResourceName");
		}
	}

	public string TimesheetClassDescription
	{
		get
		{
			return _TimesheetClassDescription;
		}
		set
		{
			_TimesheetClassDescription = value;
			OnPropertyChanged("TimesheetClassDescription");
		}
	}

	public Guid TimesheetClassId
	{
		get
		{
			return _TimesheetClassId;
		}
		set
		{
			_TimesheetClassId = value;
			OnPropertyChanged("TimesheetClassId");
		}
	}

	public string TimesheetClassName
	{
		get
		{
			return _TimesheetClassName;
		}
		set
		{
			_TimesheetClassName = value;
			OnPropertyChanged("TimesheetClassName");
		}
	}

	public byte TimesheetClassType
	{
		get
		{
			return _TimesheetClassType;
		}
		set
		{
			_TimesheetClassType = value;
			OnPropertyChanged("TimesheetClassType");
		}
	}

	public Guid TimesheetId
	{
		get
		{
			return _TimesheetId;
		}
		set
		{
			_TimesheetId = value;
			OnPropertyChanged("TimesheetId");
		}
	}

	public string TimesheetLineComment
	{
		get
		{
			return _TimesheetLineComment;
		}
		set
		{
			_TimesheetLineComment = value;
			OnPropertyChanged("TimesheetLineComment");
		}
	}

	public Guid TimesheetLineId
	{
		get
		{
			return _TimesheetLineId;
		}
		set
		{
			_TimesheetLineId = value;
			OnPropertyChanged("TimesheetLineId");
		}
	}

	public string TimesheetLineStatus
	{
		get
		{
			return _TimesheetLineStatus;
		}
		set
		{
			_TimesheetLineStatus = value;
			OnPropertyChanged("TimesheetLineStatus");
		}
	}

	public byte? TimesheetLineStatusId
	{
		get
		{
			return _TimesheetLineStatusId;
		}
		set
		{
			_TimesheetLineStatusId = value;
			OnPropertyChanged("TimesheetLineStatusId");
		}
	}

	public string TimesheetName
	{
		get
		{
			return _TimesheetName;
		}
		set
		{
			_TimesheetName = value;
			OnPropertyChanged("TimesheetName");
		}
	}

	public string TimesheetOwner
	{
		get
		{
			return _TimesheetOwner;
		}
		set
		{
			_TimesheetOwner = value;
			OnPropertyChanged("TimesheetOwner");
		}
	}

	public Guid TimesheetOwnerId
	{
		get
		{
			return _TimesheetOwnerId;
		}
		set
		{
			_TimesheetOwnerId = value;
			OnPropertyChanged("TimesheetOwnerId");
		}
	}

	public Guid TimesheetPeriodId
	{
		get
		{
			return _TimesheetPeriodId;
		}
		set
		{
			_TimesheetPeriodId = value;
			OnPropertyChanged("TimesheetPeriodId");
		}
	}

	public string TimesheetPeriodName
	{
		get
		{
			return _TimesheetPeriodName;
		}
		set
		{
			_TimesheetPeriodName = value;
			OnPropertyChanged("TimesheetPeriodName");
		}
	}

	public string TimesheetPeriodStatus
	{
		get
		{
			return _TimesheetPeriodStatus;
		}
		set
		{
			_TimesheetPeriodStatus = value;
			OnPropertyChanged("TimesheetPeriodStatus");
		}
	}

	public byte TimesheetPeriodStatusId
	{
		get
		{
			return _TimesheetPeriodStatusId;
		}
		set
		{
			_TimesheetPeriodStatusId = value;
			OnPropertyChanged("TimesheetPeriodStatusId");
		}
	}

	public string TimesheetStatus
	{
		get
		{
			return _TimesheetStatus;
		}
		set
		{
			_TimesheetStatus = value;
			OnPropertyChanged("TimesheetStatus");
		}
	}

	public byte TimesheetStatusId
	{
		get
		{
			return _TimesheetStatusId;
		}
		set
		{
			_TimesheetStatusId = value;
			OnPropertyChanged("TimesheetStatusId");
		}
	}

	public DataServiceCollection<TimesheetLineActualData> Actuals
	{
		get
		{
			return _Actuals;
		}
		set
		{
			_Actuals = value;
			OnPropertyChanged("Actuals");
		}
	}

	public Resource ApproverResource
	{
		get
		{
			return _ApproverResource;
		}
		set
		{
			_ApproverResource = value;
			OnPropertyChanged("ApproverResource");
		}
	}

	public Timesheet Timesheet
	{
		get
		{
			return _Timesheet;
		}
		set
		{
			_Timesheet = value;
			OnPropertyChanged("Timesheet");
		}
	}

	public TimesheetClass TimesheetClass
	{
		get
		{
			return _TimesheetClass;
		}
		set
		{
			_TimesheetClass = value;
			OnPropertyChanged("TimesheetClass");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}

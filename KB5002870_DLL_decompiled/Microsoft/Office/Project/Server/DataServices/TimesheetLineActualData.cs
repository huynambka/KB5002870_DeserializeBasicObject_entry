using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "TimesheetLineId", "AdjustmentIndex", "TimeByDay" })]
[EntitySet("TimesheetLineActualDataSet")]
public class TimesheetLineActualData : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private decimal _ActualOvertimeWorkBillable;

	private decimal _ActualOvertimeWorkNonBillable;

	private decimal _ActualWorkBillable;

	private decimal _ActualWorkNonBillable;

	private int _AdjustmentIndex;

	private string _Comment;

	private DateTime _CreatedDate;

	private string _LastChangedResourceName;

	private decimal _PlannedWork;

	private string _ResourceName;

	private DateTime _TimeByDay;

	private byte _TimeByDay_DayOfMonth;

	private byte _TimeByDay_DayOfWeek;

	private Guid _TimesheetLineId;

	private DateTime _TimesheetLineModifiedDate;

	private Resource _LastChangedByResource;

	private Time _Time;

	private TimesheetLine _TimesheetLine;

	public decimal ActualOvertimeWorkBillable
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

	public decimal ActualOvertimeWorkNonBillable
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

	public decimal ActualWorkBillable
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

	public decimal ActualWorkNonBillable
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

	public int AdjustmentIndex
	{
		get
		{
			return _AdjustmentIndex;
		}
		set
		{
			_AdjustmentIndex = value;
			OnPropertyChanged("AdjustmentIndex");
		}
	}

	public string Comment
	{
		get
		{
			return _Comment;
		}
		set
		{
			_Comment = value;
			OnPropertyChanged("Comment");
		}
	}

	public DateTime CreatedDate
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

	public string LastChangedResourceName
	{
		get
		{
			return _LastChangedResourceName;
		}
		set
		{
			_LastChangedResourceName = value;
			OnPropertyChanged("LastChangedResourceName");
		}
	}

	public decimal PlannedWork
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

	public string ResourceName
	{
		get
		{
			return _ResourceName;
		}
		set
		{
			_ResourceName = value;
			OnPropertyChanged("ResourceName");
		}
	}

	public DateTime TimeByDay
	{
		get
		{
			return _TimeByDay;
		}
		set
		{
			_TimeByDay = value;
			OnPropertyChanged("TimeByDay");
		}
	}

	public byte TimeByDay_DayOfMonth
	{
		get
		{
			return _TimeByDay_DayOfMonth;
		}
		set
		{
			_TimeByDay_DayOfMonth = value;
			OnPropertyChanged("TimeByDay_DayOfMonth");
		}
	}

	public byte TimeByDay_DayOfWeek
	{
		get
		{
			return _TimeByDay_DayOfWeek;
		}
		set
		{
			_TimeByDay_DayOfWeek = value;
			OnPropertyChanged("TimeByDay_DayOfWeek");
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

	public DateTime TimesheetLineModifiedDate
	{
		get
		{
			return _TimesheetLineModifiedDate;
		}
		set
		{
			_TimesheetLineModifiedDate = value;
			OnPropertyChanged("TimesheetLineModifiedDate");
		}
	}

	public Resource LastChangedByResource
	{
		get
		{
			return _LastChangedByResource;
		}
		set
		{
			_LastChangedByResource = value;
			OnPropertyChanged("LastChangedByResource");
		}
	}

	public Time Time
	{
		get
		{
			return _Time;
		}
		set
		{
			_Time = value;
			OnPropertyChanged("Time");
		}
	}

	public TimesheetLine TimesheetLine
	{
		get
		{
			return _TimesheetLine;
		}
		set
		{
			_TimesheetLine = value;
			OnPropertyChanged("TimesheetLine");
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

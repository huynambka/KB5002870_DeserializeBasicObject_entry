using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "TaskId", "TimeByDay", "BaselineNumber" })]
[EntitySet("TaskBaselineTimephasedDataSet")]
public class TaskBaselineTimephasedData : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private int _BaselineNumber;

	private Guid? _FiscalPeriodId;

	private Guid _ProjectId;

	private string _ProjectName;

	private decimal _TaskBaselineBudgetCost;

	private decimal _TaskBaselineBudgetWork;

	private decimal _TaskBaselineCost;

	private decimal _TaskBaselineFixedCost;

	private DateTime? _TaskBaselineModifiedDate;

	private decimal _TaskBaselineWork;

	private Guid _TaskId;

	private string _TaskName;

	private DateTime _TimeByDay;

	private Project _Project;

	private Task _Task;

	private DataServiceCollection<TaskBaseline> _TaskBaselines = new DataServiceCollection<TaskBaseline>((IEnumerable<TaskBaseline>)null, (TrackingMode)0);

	private Time _Time;

	public int BaselineNumber
	{
		get
		{
			return _BaselineNumber;
		}
		set
		{
			_BaselineNumber = value;
			OnPropertyChanged("BaselineNumber");
		}
	}

	public Guid? FiscalPeriodId
	{
		get
		{
			return _FiscalPeriodId;
		}
		set
		{
			_FiscalPeriodId = value;
			OnPropertyChanged("FiscalPeriodId");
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

	public decimal TaskBaselineBudgetCost
	{
		get
		{
			return _TaskBaselineBudgetCost;
		}
		set
		{
			_TaskBaselineBudgetCost = value;
			OnPropertyChanged("TaskBaselineBudgetCost");
		}
	}

	public decimal TaskBaselineBudgetWork
	{
		get
		{
			return _TaskBaselineBudgetWork;
		}
		set
		{
			_TaskBaselineBudgetWork = value;
			OnPropertyChanged("TaskBaselineBudgetWork");
		}
	}

	public decimal TaskBaselineCost
	{
		get
		{
			return _TaskBaselineCost;
		}
		set
		{
			_TaskBaselineCost = value;
			OnPropertyChanged("TaskBaselineCost");
		}
	}

	public decimal TaskBaselineFixedCost
	{
		get
		{
			return _TaskBaselineFixedCost;
		}
		set
		{
			_TaskBaselineFixedCost = value;
			OnPropertyChanged("TaskBaselineFixedCost");
		}
	}

	public DateTime? TaskBaselineModifiedDate
	{
		get
		{
			return _TaskBaselineModifiedDate;
		}
		set
		{
			_TaskBaselineModifiedDate = value;
			OnPropertyChanged("TaskBaselineModifiedDate");
		}
	}

	public decimal TaskBaselineWork
	{
		get
		{
			return _TaskBaselineWork;
		}
		set
		{
			_TaskBaselineWork = value;
			OnPropertyChanged("TaskBaselineWork");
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

	public Project Project
	{
		get
		{
			return _Project;
		}
		set
		{
			_Project = value;
			OnPropertyChanged("Project");
		}
	}

	public Task Task
	{
		get
		{
			return _Task;
		}
		set
		{
			_Task = value;
			OnPropertyChanged("Task");
		}
	}

	public DataServiceCollection<TaskBaseline> TaskBaselines
	{
		get
		{
			return _TaskBaselines;
		}
		set
		{
			_TaskBaselines = value;
			OnPropertyChanged("TaskBaselines");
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

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}

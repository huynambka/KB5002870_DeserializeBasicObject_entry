using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "TaskId", "TimeByDay" })]
[EntitySet("TaskTimephasedDataSet")]
public class TaskTimephasedData : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private Guid _ProjectId;

	private Guid? _FiscalPeriodId;

	private string _ProjectName;

	private decimal? _TaskActualCost;

	private decimal? _TaskActualWork;

	private decimal? _TaskBudgetCost;

	private decimal? _TaskBudgetWork;

	private decimal? _TaskCost;

	private Guid _TaskId;

	private bool _TaskIsActive;

	private bool? _TaskIsProjectSummary;

	private DateTime? _TaskModifiedDate;

	private string _TaskName;

	private decimal? _TaskOvertimeWork;

	private decimal? _TaskResourcePlanWork;

	private decimal? _TaskWork;

	private DateTime _TimeByDay;

	private Project _Project;

	private Task _Task;

	private Time _Time;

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

	public decimal? TaskActualCost
	{
		get
		{
			return _TaskActualCost;
		}
		set
		{
			_TaskActualCost = value;
			OnPropertyChanged("TaskActualCost");
		}
	}

	public decimal? TaskActualWork
	{
		get
		{
			return _TaskActualWork;
		}
		set
		{
			_TaskActualWork = value;
			OnPropertyChanged("TaskActualWork");
		}
	}

	public decimal? TaskBudgetCost
	{
		get
		{
			return _TaskBudgetCost;
		}
		set
		{
			_TaskBudgetCost = value;
			OnPropertyChanged("TaskBudgetCost");
		}
	}

	public decimal? TaskBudgetWork
	{
		get
		{
			return _TaskBudgetWork;
		}
		set
		{
			_TaskBudgetWork = value;
			OnPropertyChanged("TaskBudgetWork");
		}
	}

	public decimal? TaskCost
	{
		get
		{
			return _TaskCost;
		}
		set
		{
			_TaskCost = value;
			OnPropertyChanged("TaskCost");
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

	public bool TaskIsActive
	{
		get
		{
			return _TaskIsActive;
		}
		set
		{
			_TaskIsActive = value;
			OnPropertyChanged("TaskIsActive");
		}
	}

	public bool? TaskIsProjectSummary
	{
		get
		{
			return _TaskIsProjectSummary;
		}
		set
		{
			_TaskIsProjectSummary = value;
			OnPropertyChanged("TaskIsProjectSummary");
		}
	}

	public DateTime? TaskModifiedDate
	{
		get
		{
			return _TaskModifiedDate;
		}
		set
		{
			_TaskModifiedDate = value;
			OnPropertyChanged("TaskModifiedDate");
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

	public decimal? TaskOvertimeWork
	{
		get
		{
			return _TaskOvertimeWork;
		}
		set
		{
			_TaskOvertimeWork = value;
			OnPropertyChanged("TaskOvertimeWork");
		}
	}

	public decimal? TaskResourcePlanWork
	{
		get
		{
			return _TaskResourcePlanWork;
		}
		set
		{
			_TaskResourcePlanWork = value;
			OnPropertyChanged("TaskResourcePlanWork");
		}
	}

	public decimal? TaskWork
	{
		get
		{
			return _TaskWork;
		}
		set
		{
			_TaskWork = value;
			OnPropertyChanged("TaskWork");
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

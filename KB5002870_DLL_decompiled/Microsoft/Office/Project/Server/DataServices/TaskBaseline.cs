using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "TaskId", "BaselineNumber" })]
[EntitySet("TaskBaselines")]
public class TaskBaseline : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private int _BaselineNumber;

	private Guid _ProjectId;

	private string _ProjectName;

	private decimal _TaskBaselineBudgetCost;

	private decimal _TaskBaselineBudgetWork;

	private decimal _TaskBaselineCost;

	private DateTime? _TaskBaselineDeliverableFinishDate;

	private DateTime? _TaskBaselineDeliverableStartDate;

	private decimal _TaskBaselineDuration;

	private string _TaskBaselineDurationString;

	private DateTime? _TaskBaselineFinishDate;

	private string _TaskBaselineFinishDateString;

	private decimal _TaskBaselineFixedCost;

	private DateTime _TaskBaselineModifiedDate;

	private DateTime? _TaskBaselineStartDate;

	private string _TaskBaselineStartDateString;

	private decimal _TaskBaselineWork;

	private Guid _TaskId;

	private string _TaskName;

	private Project _Project;

	private Task _Task;

	private DataServiceCollection<TaskBaselineTimephasedData> _TaskBaselineTimephasedDataSet = new DataServiceCollection<TaskBaselineTimephasedData>((IEnumerable<TaskBaselineTimephasedData>)null, (TrackingMode)0);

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

	public DateTime? TaskBaselineDeliverableFinishDate
	{
		get
		{
			return _TaskBaselineDeliverableFinishDate;
		}
		set
		{
			_TaskBaselineDeliverableFinishDate = value;
			OnPropertyChanged("TaskBaselineDeliverableFinishDate");
		}
	}

	public DateTime? TaskBaselineDeliverableStartDate
	{
		get
		{
			return _TaskBaselineDeliverableStartDate;
		}
		set
		{
			_TaskBaselineDeliverableStartDate = value;
			OnPropertyChanged("TaskBaselineDeliverableStartDate");
		}
	}

	public decimal TaskBaselineDuration
	{
		get
		{
			return _TaskBaselineDuration;
		}
		set
		{
			_TaskBaselineDuration = value;
			OnPropertyChanged("TaskBaselineDuration");
		}
	}

	public string TaskBaselineDurationString
	{
		get
		{
			return _TaskBaselineDurationString;
		}
		set
		{
			_TaskBaselineDurationString = value;
			OnPropertyChanged("TaskBaselineDurationString");
		}
	}

	public DateTime? TaskBaselineFinishDate
	{
		get
		{
			return _TaskBaselineFinishDate;
		}
		set
		{
			_TaskBaselineFinishDate = value;
			OnPropertyChanged("TaskBaselineFinishDate");
		}
	}

	public string TaskBaselineFinishDateString
	{
		get
		{
			return _TaskBaselineFinishDateString;
		}
		set
		{
			_TaskBaselineFinishDateString = value;
			OnPropertyChanged("TaskBaselineFinishDateString");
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

	public DateTime TaskBaselineModifiedDate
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

	public DateTime? TaskBaselineStartDate
	{
		get
		{
			return _TaskBaselineStartDate;
		}
		set
		{
			_TaskBaselineStartDate = value;
			OnPropertyChanged("TaskBaselineStartDate");
		}
	}

	public string TaskBaselineStartDateString
	{
		get
		{
			return _TaskBaselineStartDateString;
		}
		set
		{
			_TaskBaselineStartDateString = value;
			OnPropertyChanged("TaskBaselineStartDateString");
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

	public DataServiceCollection<TaskBaselineTimephasedData> TaskBaselineTimephasedDataSet
	{
		get
		{
			return _TaskBaselineTimephasedDataSet;
		}
		set
		{
			_TaskBaselineTimephasedDataSet = value;
			OnPropertyChanged("TaskBaselineTimephasedDataSet");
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

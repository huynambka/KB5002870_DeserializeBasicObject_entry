using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "AssignmentId", "TimeByDay" })]
[EntitySet("AssignmentTimephasedDataSet")]
public class AssignmentTimephasedData : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private decimal? _AssignmentActualCost;

	private decimal? _AssignmentActualOvertimeCost;

	private decimal? _AssignmentActualOvertimeWork;

	private decimal _AssignmentActualRegularCost;

	private decimal _AssignmentActualRegularWork;

	private decimal? _AssignmentActualWork;

	private decimal _AssignmentBudgetCost;

	private decimal _AssignmentBudgetMaterialWork;

	private decimal _AssignmentBudgetWork;

	private decimal _AssignmentCombinedWork;

	private decimal? _AssignmentCost;

	private Guid _AssignmentId;

	private decimal? _AssignmentMaterialActualWork;

	private decimal? _AssignmentMaterialWork;

	private DateTime? _AssignmentModifiedDate;

	private decimal? _AssignmentOvertimeCost;

	private decimal? _AssignmentOvertimeWork;

	private decimal _AssignmentRegularCost;

	private decimal _AssignmentRegularWork;

	private decimal _AssignmentRemainingCost;

	private decimal _AssignmentRemainingOvertimeCost;

	private decimal _AssignmentRemainingOvertimeWork;

	private decimal _AssignmentRemainingRegularCost;

	private decimal _AssignmentRemainingRegularWork;

	private decimal _AssignmentRemainingWork;

	private decimal _AssignmentResourcePlanWork;

	private decimal? _AssignmentWork;

	private Guid? _FiscalPeriodId;

	private Guid _ProjectId;

	private string _ProjectName;

	private Guid _ResourceId;

	private Guid _TaskId;

	private bool _TaskIsActive;

	private string _TaskName;

	private DateTime _TimeByDay;

	private Assignment _Assignment;

	private Project _Project;

	private Task _Task;

	private Time _Time;

	public decimal? AssignmentActualCost
	{
		get
		{
			return _AssignmentActualCost;
		}
		set
		{
			_AssignmentActualCost = value;
			OnPropertyChanged("AssignmentActualCost");
		}
	}

	public decimal? AssignmentActualOvertimeCost
	{
		get
		{
			return _AssignmentActualOvertimeCost;
		}
		set
		{
			_AssignmentActualOvertimeCost = value;
			OnPropertyChanged("AssignmentActualOvertimeCost");
		}
	}

	public decimal? AssignmentActualOvertimeWork
	{
		get
		{
			return _AssignmentActualOvertimeWork;
		}
		set
		{
			_AssignmentActualOvertimeWork = value;
			OnPropertyChanged("AssignmentActualOvertimeWork");
		}
	}

	public decimal AssignmentActualRegularCost
	{
		get
		{
			return _AssignmentActualRegularCost;
		}
		set
		{
			_AssignmentActualRegularCost = value;
			OnPropertyChanged("AssignmentActualRegularCost");
		}
	}

	public decimal AssignmentActualRegularWork
	{
		get
		{
			return _AssignmentActualRegularWork;
		}
		set
		{
			_AssignmentActualRegularWork = value;
			OnPropertyChanged("AssignmentActualRegularWork");
		}
	}

	public decimal? AssignmentActualWork
	{
		get
		{
			return _AssignmentActualWork;
		}
		set
		{
			_AssignmentActualWork = value;
			OnPropertyChanged("AssignmentActualWork");
		}
	}

	public decimal AssignmentBudgetCost
	{
		get
		{
			return _AssignmentBudgetCost;
		}
		set
		{
			_AssignmentBudgetCost = value;
			OnPropertyChanged("AssignmentBudgetCost");
		}
	}

	public decimal AssignmentBudgetMaterialWork
	{
		get
		{
			return _AssignmentBudgetMaterialWork;
		}
		set
		{
			_AssignmentBudgetMaterialWork = value;
			OnPropertyChanged("AssignmentBudgetMaterialWork");
		}
	}

	public decimal AssignmentBudgetWork
	{
		get
		{
			return _AssignmentBudgetWork;
		}
		set
		{
			_AssignmentBudgetWork = value;
			OnPropertyChanged("AssignmentBudgetWork");
		}
	}

	public decimal AssignmentCombinedWork
	{
		get
		{
			return _AssignmentCombinedWork;
		}
		set
		{
			_AssignmentCombinedWork = value;
			OnPropertyChanged("AssignmentCombinedWork");
		}
	}

	public decimal? AssignmentCost
	{
		get
		{
			return _AssignmentCost;
		}
		set
		{
			_AssignmentCost = value;
			OnPropertyChanged("AssignmentCost");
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

	public decimal? AssignmentMaterialActualWork
	{
		get
		{
			return _AssignmentMaterialActualWork;
		}
		set
		{
			_AssignmentMaterialActualWork = value;
			OnPropertyChanged("AssignmentMaterialActualWork");
		}
	}

	public decimal? AssignmentMaterialWork
	{
		get
		{
			return _AssignmentMaterialWork;
		}
		set
		{
			_AssignmentMaterialWork = value;
			OnPropertyChanged("AssignmentMaterialWork");
		}
	}

	public DateTime? AssignmentModifiedDate
	{
		get
		{
			return _AssignmentModifiedDate;
		}
		set
		{
			_AssignmentModifiedDate = value;
			OnPropertyChanged("AssignmentModifiedDate");
		}
	}

	public decimal? AssignmentOvertimeCost
	{
		get
		{
			return _AssignmentOvertimeCost;
		}
		set
		{
			_AssignmentOvertimeCost = value;
			OnPropertyChanged("AssignmentOvertimeCost");
		}
	}

	public decimal? AssignmentOvertimeWork
	{
		get
		{
			return _AssignmentOvertimeWork;
		}
		set
		{
			_AssignmentOvertimeWork = value;
			OnPropertyChanged("AssignmentOvertimeWork");
		}
	}

	public decimal AssignmentRegularCost
	{
		get
		{
			return _AssignmentRegularCost;
		}
		set
		{
			_AssignmentRegularCost = value;
			OnPropertyChanged("AssignmentRegularCost");
		}
	}

	public decimal AssignmentRegularWork
	{
		get
		{
			return _AssignmentRegularWork;
		}
		set
		{
			_AssignmentRegularWork = value;
			OnPropertyChanged("AssignmentRegularWork");
		}
	}

	public decimal AssignmentRemainingCost
	{
		get
		{
			return _AssignmentRemainingCost;
		}
		set
		{
			_AssignmentRemainingCost = value;
			OnPropertyChanged("AssignmentRemainingCost");
		}
	}

	public decimal AssignmentRemainingOvertimeCost
	{
		get
		{
			return _AssignmentRemainingOvertimeCost;
		}
		set
		{
			_AssignmentRemainingOvertimeCost = value;
			OnPropertyChanged("AssignmentRemainingOvertimeCost");
		}
	}

	public decimal AssignmentRemainingOvertimeWork
	{
		get
		{
			return _AssignmentRemainingOvertimeWork;
		}
		set
		{
			_AssignmentRemainingOvertimeWork = value;
			OnPropertyChanged("AssignmentRemainingOvertimeWork");
		}
	}

	public decimal AssignmentRemainingRegularCost
	{
		get
		{
			return _AssignmentRemainingRegularCost;
		}
		set
		{
			_AssignmentRemainingRegularCost = value;
			OnPropertyChanged("AssignmentRemainingRegularCost");
		}
	}

	public decimal AssignmentRemainingRegularWork
	{
		get
		{
			return _AssignmentRemainingRegularWork;
		}
		set
		{
			_AssignmentRemainingRegularWork = value;
			OnPropertyChanged("AssignmentRemainingRegularWork");
		}
	}

	public decimal AssignmentRemainingWork
	{
		get
		{
			return _AssignmentRemainingWork;
		}
		set
		{
			_AssignmentRemainingWork = value;
			OnPropertyChanged("AssignmentRemainingWork");
		}
	}

	public decimal AssignmentResourcePlanWork
	{
		get
		{
			return _AssignmentResourcePlanWork;
		}
		set
		{
			_AssignmentResourcePlanWork = value;
			OnPropertyChanged("AssignmentResourcePlanWork");
		}
	}

	public decimal? AssignmentWork
	{
		get
		{
			return _AssignmentWork;
		}
		set
		{
			_AssignmentWork = value;
			OnPropertyChanged("AssignmentWork");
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

	public Guid ResourceId
	{
		get
		{
			return _ResourceId;
		}
		set
		{
			_ResourceId = value;
			OnPropertyChanged("ResourceId");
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

	public Assignment Assignment
	{
		get
		{
			return _Assignment;
		}
		set
		{
			_Assignment = value;
			OnPropertyChanged("Assignment");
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

using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "AssignmentId", "TimeByDay", "BaselineNumber" })]
[EntitySet("AssignmentBaselineTimephasedDataSet")]
public class AssignmentBaselineTimephasedData : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private decimal _AssignmentBaselineBudgetCost;

	private decimal _AssignmentBaselineBudgetMaterialWork;

	private decimal _AssignmentBaselineBudgetWork;

	private decimal _AssignmentBaselineCost;

	private decimal _AssignmentBaselineMaterialWork;

	private DateTime? _AssignmentBaselineModifiedDate;

	private decimal _AssignmentBaselineWork;

	private Guid _AssignmentId;

	private int _BaselineNumber;

	private Guid? _FiscalPeriodId;

	private Guid _ProjectId;

	private string _ProjectName;

	private Guid? _ResourceId;

	private Guid _TaskId;

	private string _TaskName;

	private DateTime _TimeByDay;

	private Assignment _Assignment;

	private AssignmentBaseline _Baseline;

	private Project _Project;

	private Task _Tasks;

	private Time _Time;

	public decimal AssignmentBaselineBudgetCost
	{
		get
		{
			return _AssignmentBaselineBudgetCost;
		}
		set
		{
			_AssignmentBaselineBudgetCost = value;
			OnPropertyChanged("AssignmentBaselineBudgetCost");
		}
	}

	public decimal AssignmentBaselineBudgetMaterialWork
	{
		get
		{
			return _AssignmentBaselineBudgetMaterialWork;
		}
		set
		{
			_AssignmentBaselineBudgetMaterialWork = value;
			OnPropertyChanged("AssignmentBaselineBudgetMaterialWork");
		}
	}

	public decimal AssignmentBaselineBudgetWork
	{
		get
		{
			return _AssignmentBaselineBudgetWork;
		}
		set
		{
			_AssignmentBaselineBudgetWork = value;
			OnPropertyChanged("AssignmentBaselineBudgetWork");
		}
	}

	public decimal AssignmentBaselineCost
	{
		get
		{
			return _AssignmentBaselineCost;
		}
		set
		{
			_AssignmentBaselineCost = value;
			OnPropertyChanged("AssignmentBaselineCost");
		}
	}

	public decimal AssignmentBaselineMaterialWork
	{
		get
		{
			return _AssignmentBaselineMaterialWork;
		}
		set
		{
			_AssignmentBaselineMaterialWork = value;
			OnPropertyChanged("AssignmentBaselineMaterialWork");
		}
	}

	public DateTime? AssignmentBaselineModifiedDate
	{
		get
		{
			return _AssignmentBaselineModifiedDate;
		}
		set
		{
			_AssignmentBaselineModifiedDate = value;
			OnPropertyChanged("AssignmentBaselineModifiedDate");
		}
	}

	public decimal AssignmentBaselineWork
	{
		get
		{
			return _AssignmentBaselineWork;
		}
		set
		{
			_AssignmentBaselineWork = value;
			OnPropertyChanged("AssignmentBaselineWork");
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

	public Guid? ResourceId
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

	public AssignmentBaseline Baseline
	{
		get
		{
			return _Baseline;
		}
		set
		{
			_Baseline = value;
			OnPropertyChanged("Baseline");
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

	public Task Tasks
	{
		get
		{
			return _Tasks;
		}
		set
		{
			_Tasks = value;
			OnPropertyChanged("Tasks");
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

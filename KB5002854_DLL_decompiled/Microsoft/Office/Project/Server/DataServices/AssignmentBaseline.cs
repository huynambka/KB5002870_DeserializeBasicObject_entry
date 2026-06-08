using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "AssignmentId", "BaselineNumber" })]
[EntitySet("AssignmentBaselines")]
public class AssignmentBaseline : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private decimal _AssignmentBaselineBudgetCost;

	private decimal _AssignmentBaselineBudgetMaterialWork;

	private decimal _AssignmentBaselineBudgetWork;

	private decimal _AssignmentBaselineCost;

	private DateTime? _AssignmentBaselineFinishDate;

	private decimal _AssignmentBaselineMaterialWork;

	private DateTime _AssignmentBaselineModifiedDate;

	private DateTime? _AssignmentBaselineStartDate;

	private decimal _AssignmentBaselineWork;

	private Guid _AssignmentId;

	private int _AssignmentType;

	private int _BaselineNumber;

	private Guid _ProjectId;

	private string _ProjectName;

	private Guid _TaskId;

	private string _TaskName;

	private Assignment _Assignment;

	private DataServiceCollection<AssignmentBaselineTimephasedData> _AssignmentBaselineTimephasedDataSet = new DataServiceCollection<AssignmentBaselineTimephasedData>((IEnumerable<AssignmentBaselineTimephasedData>)null, (TrackingMode)0);

	private Project _Project;

	private Task _Task;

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

	public DateTime? AssignmentBaselineFinishDate
	{
		get
		{
			return _AssignmentBaselineFinishDate;
		}
		set
		{
			_AssignmentBaselineFinishDate = value;
			OnPropertyChanged("AssignmentBaselineFinishDate");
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

	public DateTime AssignmentBaselineModifiedDate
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

	public DateTime? AssignmentBaselineStartDate
	{
		get
		{
			return _AssignmentBaselineStartDate;
		}
		set
		{
			_AssignmentBaselineStartDate = value;
			OnPropertyChanged("AssignmentBaselineStartDate");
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

	public int AssignmentType
	{
		get
		{
			return _AssignmentType;
		}
		set
		{
			_AssignmentType = value;
			OnPropertyChanged("AssignmentType");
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

	public DataServiceCollection<AssignmentBaselineTimephasedData> AssignmentBaselineTimephasedDataSet
	{
		get
		{
			return _AssignmentBaselineTimephasedDataSet;
		}
		set
		{
			_AssignmentBaselineTimephasedDataSet = value;
			OnPropertyChanged("AssignmentBaselineTimephasedDataSet");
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

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}

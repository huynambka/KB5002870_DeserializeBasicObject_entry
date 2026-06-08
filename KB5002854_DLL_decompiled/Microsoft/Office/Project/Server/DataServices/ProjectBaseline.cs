using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "BaselineNumber" })]
[EntitySet("ProjectBaselines")]
public class ProjectBaseline : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private int _BaselineNumber;

	private decimal _ProjectBaselineBudgetCost;

	private decimal _ProjectBaselineBudgetWork;

	private decimal _ProjectBaselineCost;

	private DateTime? _ProjectBaselineDeliverableFinishDate;

	private DateTime? _ProjectBaselineDeliverableStartDate;

	private decimal _ProjectBaselineDuration;

	private string _ProjectBaselineDurationString;

	private DateTime? _ProjectBaselineFinishDate;

	private string _ProjectBaselineFinishDateString;

	private decimal _ProjectBaselineFixedCost;

	private DateTime _ProjectBaselineModifiedDate;

	private DateTime? _ProjectBaselineStartDate;

	private string _ProjectBaselineStartDateString;

	private decimal _ProjectBaselineWork;

	private Guid _ProjectId;

	private string _ProjectName;

	private Guid _TaskId;

	private Project _Project;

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

	public decimal ProjectBaselineBudgetCost
	{
		get
		{
			return _ProjectBaselineBudgetCost;
		}
		set
		{
			_ProjectBaselineBudgetCost = value;
			OnPropertyChanged("ProjectBaselineBudgetCost");
		}
	}

	public decimal ProjectBaselineBudgetWork
	{
		get
		{
			return _ProjectBaselineBudgetWork;
		}
		set
		{
			_ProjectBaselineBudgetWork = value;
			OnPropertyChanged("ProjectBaselineBudgetWork");
		}
	}

	public decimal ProjectBaselineCost
	{
		get
		{
			return _ProjectBaselineCost;
		}
		set
		{
			_ProjectBaselineCost = value;
			OnPropertyChanged("ProjectBaselineCost");
		}
	}

	public DateTime? ProjectBaselineDeliverableFinishDate
	{
		get
		{
			return _ProjectBaselineDeliverableFinishDate;
		}
		set
		{
			_ProjectBaselineDeliverableFinishDate = value;
			OnPropertyChanged("ProjectBaselineDeliverableFinishDate");
		}
	}

	public DateTime? ProjectBaselineDeliverableStartDate
	{
		get
		{
			return _ProjectBaselineDeliverableStartDate;
		}
		set
		{
			_ProjectBaselineDeliverableStartDate = value;
			OnPropertyChanged("ProjectBaselineDeliverableStartDate");
		}
	}

	public decimal ProjectBaselineDuration
	{
		get
		{
			return _ProjectBaselineDuration;
		}
		set
		{
			_ProjectBaselineDuration = value;
			OnPropertyChanged("ProjectBaselineDuration");
		}
	}

	public string ProjectBaselineDurationString
	{
		get
		{
			return _ProjectBaselineDurationString;
		}
		set
		{
			_ProjectBaselineDurationString = value;
			OnPropertyChanged("ProjectBaselineDurationString");
		}
	}

	public DateTime? ProjectBaselineFinishDate
	{
		get
		{
			return _ProjectBaselineFinishDate;
		}
		set
		{
			_ProjectBaselineFinishDate = value;
			OnPropertyChanged("ProjectBaselineFinishDate");
		}
	}

	public string ProjectBaselineFinishDateString
	{
		get
		{
			return _ProjectBaselineFinishDateString;
		}
		set
		{
			_ProjectBaselineFinishDateString = value;
			OnPropertyChanged("ProjectBaselineFinishDateString");
		}
	}

	public decimal ProjectBaselineFixedCost
	{
		get
		{
			return _ProjectBaselineFixedCost;
		}
		set
		{
			_ProjectBaselineFixedCost = value;
			OnPropertyChanged("ProjectBaselineFixedCost");
		}
	}

	public DateTime ProjectBaselineModifiedDate
	{
		get
		{
			return _ProjectBaselineModifiedDate;
		}
		set
		{
			_ProjectBaselineModifiedDate = value;
			OnPropertyChanged("ProjectBaselineModifiedDate");
		}
	}

	public DateTime? ProjectBaselineStartDate
	{
		get
		{
			return _ProjectBaselineStartDate;
		}
		set
		{
			_ProjectBaselineStartDate = value;
			OnPropertyChanged("ProjectBaselineStartDate");
		}
	}

	public string ProjectBaselineStartDateString
	{
		get
		{
			return _ProjectBaselineStartDateString;
		}
		set
		{
			_ProjectBaselineStartDateString = value;
			OnPropertyChanged("ProjectBaselineStartDateString");
		}
	}

	public decimal ProjectBaselineWork
	{
		get
		{
			return _ProjectBaselineWork;
		}
		set
		{
			_ProjectBaselineWork = value;
			OnPropertyChanged("ProjectBaselineWork");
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

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}

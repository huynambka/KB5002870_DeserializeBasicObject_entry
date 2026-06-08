using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "ResourceId", "TimeByDay" })]
[EntitySet("ResourceDemandTimephasedDataSet")]
public class ResourceDemandTimephasedData : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private Guid? _FiscalPeriodId;

	private Guid _ProjectId;

	private string _ProjectName;

	private decimal? _ResourceDemand;

	private DateTime? _ResourceDemandModifiedDate;

	private Guid _ResourceId;

	private string _ResourceName;

	private DateTime? _ResourcePlanUtilizationDate;

	private short? _ResourcePlanUtilizationType;

	private DateTime _TimeByDay;

	private Resource _Resource;

	private Project _Project;

	private Time _Time;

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

	public decimal? ResourceDemand
	{
		get
		{
			return _ResourceDemand;
		}
		set
		{
			_ResourceDemand = value;
			OnPropertyChanged("ResourceDemand");
		}
	}

	public DateTime? ResourceDemandModifiedDate
	{
		get
		{
			return _ResourceDemandModifiedDate;
		}
		set
		{
			_ResourceDemandModifiedDate = value;
			OnPropertyChanged("ResourceDemandModifiedDate");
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

	public DateTime? ResourcePlanUtilizationDate
	{
		get
		{
			return _ResourcePlanUtilizationDate;
		}
		set
		{
			_ResourcePlanUtilizationDate = value;
			OnPropertyChanged("ResourcePlanUtilizationDate");
		}
	}

	public short? ResourcePlanUtilizationType
	{
		get
		{
			return _ResourcePlanUtilizationType;
		}
		set
		{
			_ResourcePlanUtilizationType = value;
			OnPropertyChanged("ResourcePlanUtilizationType");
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

	public Resource Resource
	{
		get
		{
			return _Resource;
		}
		set
		{
			_Resource = value;
			OnPropertyChanged("Resource");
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

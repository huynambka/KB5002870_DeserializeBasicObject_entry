using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("PrioritizationId")]
[EntitySet("Prioritizations")]
public class Prioritization : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private double? _ConsistencyRatio;

	private Guid? _CreatedByResourceId;

	private string _CreatedByResourceName;

	private Guid? _DepartmentId;

	private string _DepartmentName;

	private Guid? _ModifiedByResourceId;

	private string _ModifiedByResourceName;

	private DateTime _PrioritizationCreatedDate;

	private string _PrioritizationDescription;

	private Guid _PrioritizationId;

	private bool _PrioritizationIsManual;

	private DateTime _PrioritizationModifiedDate;

	private string _PrioritizationName;

	private Resource _CreatedByResource;

	private Resource _ModifiedByResource;

	private DataServiceCollection<PrioritizationDriver> _PrioritizationDrivers = new DataServiceCollection<PrioritizationDriver>((IEnumerable<PrioritizationDriver>)null, (TrackingMode)0);

	private DataServiceCollection<PrioritizationDriverRelation> _PrioritizationDriverRelations = new DataServiceCollection<PrioritizationDriverRelation>((IEnumerable<PrioritizationDriverRelation>)null, (TrackingMode)0);

	public double? ConsistencyRatio
	{
		get
		{
			return _ConsistencyRatio;
		}
		set
		{
			_ConsistencyRatio = value;
			OnPropertyChanged("ConsistencyRatio");
		}
	}

	public Guid? CreatedByResourceId
	{
		get
		{
			return _CreatedByResourceId;
		}
		set
		{
			_CreatedByResourceId = value;
			OnPropertyChanged("CreatedByResourceId");
		}
	}

	public string CreatedByResourceName
	{
		get
		{
			return _CreatedByResourceName;
		}
		set
		{
			_CreatedByResourceName = value;
			OnPropertyChanged("CreatedByResourceName");
		}
	}

	public Guid? DepartmentId
	{
		get
		{
			return _DepartmentId;
		}
		set
		{
			_DepartmentId = value;
			OnPropertyChanged("DepartmentId");
		}
	}

	public string DepartmentName
	{
		get
		{
			return _DepartmentName;
		}
		set
		{
			_DepartmentName = value;
			OnPropertyChanged("DepartmentName");
		}
	}

	public Guid? ModifiedByResourceId
	{
		get
		{
			return _ModifiedByResourceId;
		}
		set
		{
			_ModifiedByResourceId = value;
			OnPropertyChanged("ModifiedByResourceId");
		}
	}

	public string ModifiedByResourceName
	{
		get
		{
			return _ModifiedByResourceName;
		}
		set
		{
			_ModifiedByResourceName = value;
			OnPropertyChanged("ModifiedByResourceName");
		}
	}

	public DateTime PrioritizationCreatedDate
	{
		get
		{
			return _PrioritizationCreatedDate;
		}
		set
		{
			_PrioritizationCreatedDate = value;
			OnPropertyChanged("PrioritizationCreatedDate");
		}
	}

	public string PrioritizationDescription
	{
		get
		{
			return _PrioritizationDescription;
		}
		set
		{
			_PrioritizationDescription = value;
			OnPropertyChanged("PrioritizationDescription");
		}
	}

	public Guid PrioritizationId
	{
		get
		{
			return _PrioritizationId;
		}
		set
		{
			_PrioritizationId = value;
			OnPropertyChanged("PrioritizationId");
		}
	}

	public bool PrioritizationIsManual
	{
		get
		{
			return _PrioritizationIsManual;
		}
		set
		{
			_PrioritizationIsManual = value;
			OnPropertyChanged("PrioritizationIsManual");
		}
	}

	public DateTime PrioritizationModifiedDate
	{
		get
		{
			return _PrioritizationModifiedDate;
		}
		set
		{
			_PrioritizationModifiedDate = value;
			OnPropertyChanged("PrioritizationModifiedDate");
		}
	}

	public string PrioritizationName
	{
		get
		{
			return _PrioritizationName;
		}
		set
		{
			_PrioritizationName = value;
			OnPropertyChanged("PrioritizationName");
		}
	}

	public Resource CreatedByResource
	{
		get
		{
			return _CreatedByResource;
		}
		set
		{
			_CreatedByResource = value;
			OnPropertyChanged("CreatedByResource");
		}
	}

	public Resource ModifiedByResource
	{
		get
		{
			return _ModifiedByResource;
		}
		set
		{
			_ModifiedByResource = value;
			OnPropertyChanged("ModifiedByResource");
		}
	}

	public DataServiceCollection<PrioritizationDriver> PrioritizationDrivers
	{
		get
		{
			return _PrioritizationDrivers;
		}
		set
		{
			_PrioritizationDrivers = value;
			OnPropertyChanged("PrioritizationDrivers");
		}
	}

	public DataServiceCollection<PrioritizationDriverRelation> PrioritizationDriverRelations
	{
		get
		{
			return _PrioritizationDriverRelations;
		}
		set
		{
			_PrioritizationDriverRelations = value;
			OnPropertyChanged("PrioritizationDriverRelations");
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

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("BusinessDriverId")]
[EntitySet("BusinessDrivers")]
public class BusinessDriver : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private DateTime _BusinessDriverCreatedDate;

	private string _BusinessDriverDescription;

	private Guid _BusinessDriverId;

	private bool _BusinessDriverIsActive;

	private DateTime _BusinessDriverModifiedDate;

	private string _BusinessDriverName;

	private Guid? _CreatedByResourceId;

	private string _CreatedByResourceName;

	private string _ImpactDescriptionExtreme;

	private string _ImpactDescriptionLow;

	private string _ImpactDescriptionModerate;

	private string _ImpactDescriptionNone;

	private string _ImpactDescriptionStrong;

	private Guid? _ModifiedByResourceId;

	private string _ModifiedByResourceName;

	private Resource _CreatedByResource;

	private DataServiceCollection<BusinessDriverDepartment> _Departments = new DataServiceCollection<BusinessDriverDepartment>((IEnumerable<BusinessDriverDepartment>)null, (TrackingMode)0);

	private Resource _ModifiedByResource;

	public DateTime BusinessDriverCreatedDate
	{
		get
		{
			return _BusinessDriverCreatedDate;
		}
		set
		{
			_BusinessDriverCreatedDate = value;
			OnPropertyChanged("BusinessDriverCreatedDate");
		}
	}

	public string BusinessDriverDescription
	{
		get
		{
			return _BusinessDriverDescription;
		}
		set
		{
			_BusinessDriverDescription = value;
			OnPropertyChanged("BusinessDriverDescription");
		}
	}

	public Guid BusinessDriverId
	{
		get
		{
			return _BusinessDriverId;
		}
		set
		{
			_BusinessDriverId = value;
			OnPropertyChanged("BusinessDriverId");
		}
	}

	public bool BusinessDriverIsActive
	{
		get
		{
			return _BusinessDriverIsActive;
		}
		set
		{
			_BusinessDriverIsActive = value;
			OnPropertyChanged("BusinessDriverIsActive");
		}
	}

	public DateTime BusinessDriverModifiedDate
	{
		get
		{
			return _BusinessDriverModifiedDate;
		}
		set
		{
			_BusinessDriverModifiedDate = value;
			OnPropertyChanged("BusinessDriverModifiedDate");
		}
	}

	public string BusinessDriverName
	{
		get
		{
			return _BusinessDriverName;
		}
		set
		{
			_BusinessDriverName = value;
			OnPropertyChanged("BusinessDriverName");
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

	public string ImpactDescriptionExtreme
	{
		get
		{
			return _ImpactDescriptionExtreme;
		}
		set
		{
			_ImpactDescriptionExtreme = value;
			OnPropertyChanged("ImpactDescriptionExtreme");
		}
	}

	public string ImpactDescriptionLow
	{
		get
		{
			return _ImpactDescriptionLow;
		}
		set
		{
			_ImpactDescriptionLow = value;
			OnPropertyChanged("ImpactDescriptionLow");
		}
	}

	public string ImpactDescriptionModerate
	{
		get
		{
			return _ImpactDescriptionModerate;
		}
		set
		{
			_ImpactDescriptionModerate = value;
			OnPropertyChanged("ImpactDescriptionModerate");
		}
	}

	public string ImpactDescriptionNone
	{
		get
		{
			return _ImpactDescriptionNone;
		}
		set
		{
			_ImpactDescriptionNone = value;
			OnPropertyChanged("ImpactDescriptionNone");
		}
	}

	public string ImpactDescriptionStrong
	{
		get
		{
			return _ImpactDescriptionStrong;
		}
		set
		{
			_ImpactDescriptionStrong = value;
			OnPropertyChanged("ImpactDescriptionStrong");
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

	public DataServiceCollection<BusinessDriverDepartment> Departments
	{
		get
		{
			return _Departments;
		}
		set
		{
			_Departments = value;
			OnPropertyChanged("Departments");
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

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}

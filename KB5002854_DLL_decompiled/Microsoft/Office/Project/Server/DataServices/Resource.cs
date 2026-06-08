using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("ResourceId")]
[EntitySet("Resources")]
public class Resource : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private string _ResourceBaseCalendar;

	private byte? _ResourceBookingType;

	private bool _ResourceCanLevel;

	private string _ResourceCode;

	private string _ResourceCostCenter;

	private decimal _ResourceCostPerUse;

	private DateTime _ResourceCreatedDate;

	private DateTime? _ResourceEarliestAvailableFrom;

	private string _ResourceEmailAddress;

	private string _ResourceGroup;

	private string _ResourceHyperlink;

	private string _ResourceHyperlinkHref;

	private Guid _ResourceId;

	private string _ResourceInitials;

	private bool _ResourceIsActive;

	private bool _ResourceIsGeneric;

	private bool _ResourceIsTeam;

	private DateTime? _ResourceLatestAvailableTo;

	private string _ResourceMaterialLabel;

	private decimal _ResourceMaxUnits;

	private DateTime _ResourceModifiedDate;

	private string _ResourceName;

	private string _ResourceNTAccount;

	private decimal _ResourceOvertimeRate;

	private decimal _ResourceStandardRate;

	private Guid _ResourceStatusId;

	private string _ResourceStatusName;

	private Guid? _ResourceTimesheetManageId;

	private short _ResourceType;

	private short? _ResourceWorkgroup;

	private string _TypeDescription;

	private string _TypeName;

	private DataServiceCollection<Assignment> _Assignments = new DataServiceCollection<Assignment>((IEnumerable<Assignment>)null, (TrackingMode)0);

	private DataServiceCollection<ResourceTimephasedData> _TimephasedInfoDataSet = new DataServiceCollection<ResourceTimephasedData>((IEnumerable<ResourceTimephasedData>)null, (TrackingMode)0);

	private DataServiceCollection<ResourceDemandTimephasedData> _ResourceDemandTimephasedInfo = new DataServiceCollection<ResourceDemandTimephasedData>((IEnumerable<ResourceDemandTimephasedData>)null, (TrackingMode)0);

	public string ResourceBaseCalendar
	{
		get
		{
			return _ResourceBaseCalendar;
		}
		set
		{
			_ResourceBaseCalendar = value;
			OnPropertyChanged("ResourceBaseCalendar");
		}
	}

	public byte? ResourceBookingType
	{
		get
		{
			return _ResourceBookingType;
		}
		set
		{
			_ResourceBookingType = value;
			OnPropertyChanged("ResourceBookingType");
		}
	}

	public bool ResourceCanLevel
	{
		get
		{
			return _ResourceCanLevel;
		}
		set
		{
			_ResourceCanLevel = value;
			OnPropertyChanged("ResourceCanLevel");
		}
	}

	public string ResourceCode
	{
		get
		{
			return _ResourceCode;
		}
		set
		{
			_ResourceCode = value;
			OnPropertyChanged("ResourceCode");
		}
	}

	public string ResourceCostCenter
	{
		get
		{
			return _ResourceCostCenter;
		}
		set
		{
			_ResourceCostCenter = value;
			OnPropertyChanged("ResourceCostCenter");
		}
	}

	public decimal ResourceCostPerUse
	{
		get
		{
			return _ResourceCostPerUse;
		}
		set
		{
			_ResourceCostPerUse = value;
			OnPropertyChanged("ResourceCostPerUse");
		}
	}

	public DateTime ResourceCreatedDate
	{
		get
		{
			return _ResourceCreatedDate;
		}
		set
		{
			_ResourceCreatedDate = value;
			OnPropertyChanged("ResourceCreatedDate");
		}
	}

	public DateTime? ResourceEarliestAvailableFrom
	{
		get
		{
			return _ResourceEarliestAvailableFrom;
		}
		set
		{
			_ResourceEarliestAvailableFrom = value;
			OnPropertyChanged("ResourceEarliestAvailableFrom");
		}
	}

	public string ResourceEmailAddress
	{
		get
		{
			return _ResourceEmailAddress;
		}
		set
		{
			_ResourceEmailAddress = value;
			OnPropertyChanged("ResourceEmailAddress");
		}
	}

	public string ResourceGroup
	{
		get
		{
			return _ResourceGroup;
		}
		set
		{
			_ResourceGroup = value;
			OnPropertyChanged("ResourceGroup");
		}
	}

	public string ResourceHyperlink
	{
		get
		{
			return _ResourceHyperlink;
		}
		set
		{
			_ResourceHyperlink = value;
			OnPropertyChanged("ResourceHyperlink");
		}
	}

	public string ResourceHyperlinkHref
	{
		get
		{
			return _ResourceHyperlinkHref;
		}
		set
		{
			_ResourceHyperlinkHref = value;
			OnPropertyChanged("ResourceHyperlinkHref");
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

	public string ResourceInitials
	{
		get
		{
			return _ResourceInitials;
		}
		set
		{
			_ResourceInitials = value;
			OnPropertyChanged("ResourceInitials");
		}
	}

	public bool ResourceIsActive
	{
		get
		{
			return _ResourceIsActive;
		}
		set
		{
			_ResourceIsActive = value;
			OnPropertyChanged("ResourceIsActive");
		}
	}

	public bool ResourceIsGeneric
	{
		get
		{
			return _ResourceIsGeneric;
		}
		set
		{
			_ResourceIsGeneric = value;
			OnPropertyChanged("ResourceIsGeneric");
		}
	}

	public bool ResourceIsTeam
	{
		get
		{
			return _ResourceIsTeam;
		}
		set
		{
			_ResourceIsTeam = value;
			OnPropertyChanged("ResourceIsTeam");
		}
	}

	public DateTime? ResourceLatestAvailableTo
	{
		get
		{
			return _ResourceLatestAvailableTo;
		}
		set
		{
			_ResourceLatestAvailableTo = value;
			OnPropertyChanged("ResourceLatestAvailableTo");
		}
	}

	public string ResourceMaterialLabel
	{
		get
		{
			return _ResourceMaterialLabel;
		}
		set
		{
			_ResourceMaterialLabel = value;
			OnPropertyChanged("ResourceMaterialLabel");
		}
	}

	public decimal ResourceMaxUnits
	{
		get
		{
			return _ResourceMaxUnits;
		}
		set
		{
			_ResourceMaxUnits = value;
			OnPropertyChanged("ResourceMaxUnits");
		}
	}

	public DateTime ResourceModifiedDate
	{
		get
		{
			return _ResourceModifiedDate;
		}
		set
		{
			_ResourceModifiedDate = value;
			OnPropertyChanged("ResourceModifiedDate");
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

	public string ResourceNTAccount
	{
		get
		{
			return _ResourceNTAccount;
		}
		set
		{
			_ResourceNTAccount = value;
			OnPropertyChanged("ResourceNTAccount");
		}
	}

	public decimal ResourceOvertimeRate
	{
		get
		{
			return _ResourceOvertimeRate;
		}
		set
		{
			_ResourceOvertimeRate = value;
			OnPropertyChanged("ResourceOvertimeRate");
		}
	}

	public decimal ResourceStandardRate
	{
		get
		{
			return _ResourceStandardRate;
		}
		set
		{
			_ResourceStandardRate = value;
			OnPropertyChanged("ResourceStandardRate");
		}
	}

	public Guid ResourceStatusId
	{
		get
		{
			return _ResourceStatusId;
		}
		set
		{
			_ResourceStatusId = value;
			OnPropertyChanged("ResourceStatusId");
		}
	}

	public string ResourceStatusName
	{
		get
		{
			return _ResourceStatusName;
		}
		set
		{
			_ResourceStatusName = value;
			OnPropertyChanged("ResourceStatusName");
		}
	}

	public Guid? ResourceTimesheetManageId
	{
		get
		{
			return _ResourceTimesheetManageId;
		}
		set
		{
			_ResourceTimesheetManageId = value;
			OnPropertyChanged("ResourceTimesheetManageId");
		}
	}

	public short ResourceType
	{
		get
		{
			return _ResourceType;
		}
		set
		{
			_ResourceType = value;
			OnPropertyChanged("ResourceType");
		}
	}

	public short? ResourceWorkgroup
	{
		get
		{
			return _ResourceWorkgroup;
		}
		set
		{
			_ResourceWorkgroup = value;
			OnPropertyChanged("ResourceWorkgroup");
		}
	}

	public string TypeDescription
	{
		get
		{
			return _TypeDescription;
		}
		set
		{
			_TypeDescription = value;
			OnPropertyChanged("TypeDescription");
		}
	}

	public string TypeName
	{
		get
		{
			return _TypeName;
		}
		set
		{
			_TypeName = value;
			OnPropertyChanged("TypeName");
		}
	}

	public DataServiceCollection<Assignment> Assignments
	{
		get
		{
			return _Assignments;
		}
		set
		{
			_Assignments = value;
			OnPropertyChanged("Assignments");
		}
	}

	public DataServiceCollection<ResourceTimephasedData> TimephasedInfoDataSet
	{
		get
		{
			return _TimephasedInfoDataSet;
		}
		set
		{
			_TimephasedInfoDataSet = value;
			OnPropertyChanged("TimephasedInfoDataSet");
		}
	}

	public DataServiceCollection<ResourceDemandTimephasedData> ResourceDemandTimephasedInfo
	{
		get
		{
			return _ResourceDemandTimephasedInfo;
		}
		set
		{
			_ResourceDemandTimephasedInfo = value;
			OnPropertyChanged("ResourceDemandTimephasedInfo");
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

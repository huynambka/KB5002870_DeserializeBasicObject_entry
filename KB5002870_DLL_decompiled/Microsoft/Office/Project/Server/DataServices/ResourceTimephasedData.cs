using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ResourceId", "TimeByDay" })]
[EntitySet("ResourceTimephasedDataSet")]
public class ResourceTimephasedData : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private decimal _BaseCapacity;

	private decimal _Capacity;

	private Guid? _FiscalPeriodId;

	private Guid _ResourceId;

	private DateTime _ResourceModifiedDate;

	private string _ResourceName;

	private DateTime _TimeByDay;

	private Resource _Resource;

	private Time _Time;

	public decimal BaseCapacity
	{
		get
		{
			return _BaseCapacity;
		}
		set
		{
			_BaseCapacity = value;
			OnPropertyChanged("BaseCapacity");
		}
	}

	public decimal Capacity
	{
		get
		{
			return _Capacity;
		}
		set
		{
			_Capacity = value;
			OnPropertyChanged("Capacity");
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

using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "PrioritizationId", "BusinessDriverId" })]
[EntitySet("PrioritizationDrivers")]
public class PrioritizationDriver : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private Guid _BusinessDriverId;

	private string _BusinessDriverName;

	private double? _BusinessDriverPriority;

	private Guid _PrioritizationId;

	private string _PrioritizationName;

	private Prioritization _Prioritization;

	private BusinessDriver _BusinessDriver;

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

	public double? BusinessDriverPriority
	{
		get
		{
			return _BusinessDriverPriority;
		}
		set
		{
			_BusinessDriverPriority = value;
			OnPropertyChanged("BusinessDriverPriority");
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

	public Prioritization Prioritization
	{
		get
		{
			return _Prioritization;
		}
		set
		{
			_Prioritization = value;
			OnPropertyChanged("Prioritization");
		}
	}

	public BusinessDriver BusinessDriver
	{
		get
		{
			return _BusinessDriver;
		}
		set
		{
			_BusinessDriver = value;
			OnPropertyChanged("BusinessDriver");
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

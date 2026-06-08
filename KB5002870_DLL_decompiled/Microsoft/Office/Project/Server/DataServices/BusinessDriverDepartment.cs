using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "BusinessDriverId", "DepartmentId" })]
[EntitySet("BusinessDriverDepartments")]
public class BusinessDriverDepartment : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private Guid _BusinessDriverId;

	private string _BusinessDriverName;

	private Guid _DepartmentId;

	private string _DepartmentName;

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

	public Guid DepartmentId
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

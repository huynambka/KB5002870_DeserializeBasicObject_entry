using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "TimesheetClassId", "DepartmentId" })]
[EntitySet("TimesheetClasses")]
public class TimesheetClass : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private Guid _DepartmentId;

	private string _DepartmentName;

	private string _Description;

	private int? _LCID;

	private Guid _TimesheetClassId;

	private string _TimesheetClassName;

	private byte _TimesheetClassType;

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

	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			_Description = value;
			OnPropertyChanged("Description");
		}
	}

	public int? LCID
	{
		get
		{
			return _LCID;
		}
		set
		{
			_LCID = value;
			OnPropertyChanged("LCID");
		}
	}

	public Guid TimesheetClassId
	{
		get
		{
			return _TimesheetClassId;
		}
		set
		{
			_TimesheetClassId = value;
			OnPropertyChanged("TimesheetClassId");
		}
	}

	public string TimesheetClassName
	{
		get
		{
			return _TimesheetClassName;
		}
		set
		{
			_TimesheetClassName = value;
			OnPropertyChanged("TimesheetClassName");
		}
	}

	public byte TimesheetClassType
	{
		get
		{
			return _TimesheetClassType;
		}
		set
		{
			_TimesheetClassType = value;
			OnPropertyChanged("TimesheetClassType");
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

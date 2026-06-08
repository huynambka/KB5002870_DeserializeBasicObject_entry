using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("PeriodId")]
[EntitySet("TimesheetPeriods")]
public class TimesheetPeriod : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private string _Description;

	private DateTime _EndDate;

	private int? _LCID;

	private Guid _PeriodId;

	private string _PeriodName;

	private byte _PeriodStatusId;

	private DateTime _StartDate;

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

	public DateTime EndDate
	{
		get
		{
			return _EndDate;
		}
		set
		{
			_EndDate = value;
			OnPropertyChanged("EndDate");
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

	public Guid PeriodId
	{
		get
		{
			return _PeriodId;
		}
		set
		{
			_PeriodId = value;
			OnPropertyChanged("PeriodId");
		}
	}

	public string PeriodName
	{
		get
		{
			return _PeriodName;
		}
		set
		{
			_PeriodName = value;
			OnPropertyChanged("PeriodName");
		}
	}

	public byte PeriodStatusId
	{
		get
		{
			return _PeriodStatusId;
		}
		set
		{
			_PeriodStatusId = value;
			OnPropertyChanged("PeriodStatusId");
		}
	}

	public DateTime StartDate
	{
		get
		{
			return _StartDate;
		}
		set
		{
			_StartDate = value;
			OnPropertyChanged("StartDate");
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

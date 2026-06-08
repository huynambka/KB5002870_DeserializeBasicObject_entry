using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("TimesheetId")]
[EntitySet("Timesheets")]
public class Timesheet : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private string _Comment;

	private string _Description;

	private DateTime _EndDate;

	private DateTime _ModifiedDate;

	private Guid _PeriodId;

	private string _PeriodName;

	private byte _PeriodStatusId;

	private DateTime _StartDate;

	private string _StatusDescription;

	private Guid _TimesheetId;

	private string _TimesheetName;

	private string _TimesheetOwner;

	private Guid _TimesheetOwnerId;

	private byte _TimesheetStatusId;

	private DataServiceCollection<TimesheetLine> _Lines = new DataServiceCollection<TimesheetLine>((IEnumerable<TimesheetLine>)null, (TrackingMode)0);

	private TimesheetPeriod _Periods;

	public string Comment
	{
		get
		{
			return _Comment;
		}
		set
		{
			_Comment = value;
			OnPropertyChanged("Comment");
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

	public DateTime ModifiedDate
	{
		get
		{
			return _ModifiedDate;
		}
		set
		{
			_ModifiedDate = value;
			OnPropertyChanged("ModifiedDate");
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

	public string StatusDescription
	{
		get
		{
			return _StatusDescription;
		}
		set
		{
			_StatusDescription = value;
			OnPropertyChanged("StatusDescription");
		}
	}

	public Guid TimesheetId
	{
		get
		{
			return _TimesheetId;
		}
		set
		{
			_TimesheetId = value;
			OnPropertyChanged("TimesheetId");
		}
	}

	public string TimesheetName
	{
		get
		{
			return _TimesheetName;
		}
		set
		{
			_TimesheetName = value;
			OnPropertyChanged("TimesheetName");
		}
	}

	public string TimesheetOwner
	{
		get
		{
			return _TimesheetOwner;
		}
		set
		{
			_TimesheetOwner = value;
			OnPropertyChanged("TimesheetOwner");
		}
	}

	public Guid TimesheetOwnerId
	{
		get
		{
			return _TimesheetOwnerId;
		}
		set
		{
			_TimesheetOwnerId = value;
			OnPropertyChanged("TimesheetOwnerId");
		}
	}

	public byte TimesheetStatusId
	{
		get
		{
			return _TimesheetStatusId;
		}
		set
		{
			_TimesheetStatusId = value;
			OnPropertyChanged("TimesheetStatusId");
		}
	}

	public DataServiceCollection<TimesheetLine> Lines
	{
		get
		{
			return _Lines;
		}
		set
		{
			_Lines = value;
			OnPropertyChanged("Lines");
		}
	}

	public TimesheetPeriod Periods
	{
		get
		{
			return _Periods;
		}
		set
		{
			_Periods = value;
			OnPropertyChanged("Periods");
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

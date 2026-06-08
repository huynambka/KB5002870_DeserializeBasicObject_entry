using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("TimeByDay")]
[EntitySet("TimeSet")]
public class Time : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private DateTime _TimeByDay;

	private byte _TimeDayOfTheMonth;

	private byte _TimeDayOfTheWeek;

	private byte _TimeMonthOfTheYear;

	private byte _TimeQuarter;

	private byte _TimeWeekOfTheYear;

	private Guid? _FiscalPeriodId;

	private string _FiscalPeriodName;

	private DateTime? _FiscalPeriodStart;

	private int? _FiscalQuarter;

	private int? _FiscalPeriodYear;

	private DateTime? _FiscalPeriodModifiedDate;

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

	public byte TimeDayOfTheMonth
	{
		get
		{
			return _TimeDayOfTheMonth;
		}
		set
		{
			_TimeDayOfTheMonth = value;
			OnPropertyChanged("TimeDayOfTheMonth");
		}
	}

	public byte TimeDayOfTheWeek
	{
		get
		{
			return _TimeDayOfTheWeek;
		}
		set
		{
			_TimeDayOfTheWeek = value;
			OnPropertyChanged("TimeDayOfTheWeek");
		}
	}

	public byte TimeMonthOfTheYear
	{
		get
		{
			return _TimeMonthOfTheYear;
		}
		set
		{
			_TimeMonthOfTheYear = value;
			OnPropertyChanged("TimeMonthOfTheYear");
		}
	}

	public byte TimeQuarter
	{
		get
		{
			return _TimeQuarter;
		}
		set
		{
			_TimeQuarter = value;
			OnPropertyChanged("TimeQuarter");
		}
	}

	public byte TimeWeekOfTheYear
	{
		get
		{
			return _TimeWeekOfTheYear;
		}
		set
		{
			_TimeWeekOfTheYear = value;
			OnPropertyChanged("TimeWeekOfTheYear");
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

	public string FiscalPeriodName
	{
		get
		{
			return _FiscalPeriodName;
		}
		set
		{
			_FiscalPeriodName = value;
			OnPropertyChanged("FiscalPeriodName");
		}
	}

	public DateTime? FiscalPeriodStart
	{
		get
		{
			return _FiscalPeriodStart;
		}
		set
		{
			_FiscalPeriodStart = value;
			OnPropertyChanged("FiscalPeriodStart");
		}
	}

	public int? FiscalQuarter
	{
		get
		{
			return _FiscalQuarter;
		}
		set
		{
			_FiscalQuarter = value;
			OnPropertyChanged("FiscalQuarter");
		}
	}

	public int? FiscalPeriodYear
	{
		get
		{
			return _FiscalPeriodYear;
		}
		set
		{
			_FiscalPeriodYear = value;
			OnPropertyChanged("FiscalPeriodYear");
		}
	}

	public DateTime? FiscalPeriodModifiedDate
	{
		get
		{
			return _FiscalPeriodModifiedDate;
		}
		set
		{
			_FiscalPeriodModifiedDate = value;
			OnPropertyChanged("FiscalPeriodModifiedDate");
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

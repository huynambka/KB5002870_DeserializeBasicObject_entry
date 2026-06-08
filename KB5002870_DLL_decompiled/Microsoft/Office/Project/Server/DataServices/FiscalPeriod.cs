using System;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey("FiscalPeriodId")]
[EntitySet("FiscalPeriods")]
public class FiscalPeriod : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private Guid _FiscalPeriodId;

	private string _FiscalPeriodName;

	private DateTime _FiscalPeriodStart;

	private DateTime _FiscalPeriodFinish;

	private int _FiscalPeriodQuarter;

	private int _FiscalPeriodYear;

	private DateTime _CreatedDate;

	private DateTime? _FiscalPeriodModifiedDate;

	public Guid FiscalPeriodId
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

	public DateTime FiscalPeriodStart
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

	public DateTime FiscalPeriodFinish
	{
		get
		{
			return _FiscalPeriodFinish;
		}
		set
		{
			_FiscalPeriodFinish = value;
			OnPropertyChanged("FiscalPeriodFinish");
		}
	}

	public int FiscalPeriodQuarter
	{
		get
		{
			return _FiscalPeriodQuarter;
		}
		set
		{
			_FiscalPeriodQuarter = value;
			OnPropertyChanged("FiscalPeriodQuarter");
		}
	}

	public int FiscalPeriodYear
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

	public DateTime CreatedDate
	{
		get
		{
			return _CreatedDate;
		}
		set
		{
			_CreatedDate = value;
			OnPropertyChanged("CreatedDate");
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
